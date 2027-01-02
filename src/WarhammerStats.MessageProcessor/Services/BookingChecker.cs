using WarhammerStats.MessageProcessor.Infrastructure;
using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.MessageProcessor.Services;

public sealed class BookingChecker
{
    private readonly IMessageStore _messageStore;

    public BookingChecker(IMessageStore messageStore)
    {
        _messageStore = messageStore;
    }

    public async Task<ProcessingResult> CheckAsync(
        QueuedMessage queued, ProcessingResult result, CancellationToken cancellationToken)
    {
        var bookingProblems = await _messageStore.FindBookingProblemsAsync(result, cancellationToken);
        var takenTables = await _messageStore.FindTakenTablesAsync(queued, result, cancellationToken);

        var canRefuse = bookingProblems.Count == 0 && IsPlaceCertain(result.Problems, takenTables);
        if (canRefuse) return RefuseTakenTables(result, takenTables);

        var problems = result.Problems.Concat(bookingProblems).ToList();
        foreach (var table in takenTables)
        {
            problems.Add($"table_taken:{table}");
        }
        if (problems.Count == 0) return result;
        return result with { Status = ProcessingStatus.NeedsReview, Problems = problems };
    }

    private static bool IsPlaceCertain(List<string> problems, List<int> tables)
    {
        var isDayDoubtful = problems.Any(problem => problem.StartsWith("several_days:"));
        if (isDayDoubtful) return false;

        foreach (var table in tables)
        {
            if (problems.Contains($"table_not_in_text:{table}")) return false;
        }
        return true;
    }

    private static ProcessingResult RefuseTakenTables(ProcessingResult result, List<int> takenTables)
    {
        if (takenTables.Count == 0) return result;

        var acceptedGames = new List<ParsedRegistration>();
        foreach (var registration in result.Answer?.Registrations ?? [])
        {
            var isTaken = registration.Table is not null && takenTables.Contains(registration.Table.Value);
            if (!isTaken) acceptedGames.Add(registration);
        }

        return result with
        {
            Status = acceptedGames.Count == 0 ? ProcessingStatus.TableTaken : result.Status,
            Answer = new ParsedMessage { Registrations = acceptedGames },
            RefusedTables = takenTables,
        };
    }
}
