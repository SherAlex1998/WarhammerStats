using WarhammerStats.MessageProcessor.Infrastructure;
using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.MessageProcessor.Services;

public sealed class RegistrationParser
{
    private readonly IReferenceDataStore _referenceDataStore;
    private readonly IRegistrationModel _model;
    private readonly int _votes;

    public RegistrationParser(IReferenceDataStore referenceDataStore, IRegistrationModel model, int votes)
    {
        _referenceDataStore = referenceDataStore;
        _model = model;
        _votes = Math.Max(1, votes);
    }

    public async Task<ProcessingResult> ParseAsync(IncomingMessage message, CancellationToken cancellationToken = default)
    {
        var referenceData = await _referenceDataStore.LoadAsync(cancellationToken);
        var systemGuard = new SystemGuard(referenceData.Systems);
        var gameFactions = GameFactions.FindFor(message.Text, referenceData, systemGuard);
        var gameReferenceData = referenceData with { Factions = gameFactions };

        var modelAnswers = new List<ModelAnswer>();
        for (var attempt = 0; attempt < _votes; attempt++)
        {
            modelAnswers.Add(await _model.ParseAsync(message.Text, gameReferenceData, attempt, cancellationToken));
        }

        var factionMatcher = AliasMatcher.ForFactions(gameFactions);
        var otherFactionMatcher = AliasMatcher.ForFactions(referenceData.Factions.Except(gameFactions));
        var cleanedAnswers = new List<ParsedMessage?>();
        foreach (var modelAnswer in modelAnswers)
        {
            cleanedAnswers.Add(AnswerCleaner.Clean(message.Text, modelAnswer.Parsed, systemGuard, factionMatcher, gameFactions));
        }

        var vote = AnswerVoting.FindMajority(cleanedAnswers);

        var problems = AnswerChecker.Check(message.Text, vote, factionMatcher, otherFactionMatcher);

        var weekdayMatcher = AliasMatcher.ForWeekdays(referenceData.Weekdays);
        var writtenWeekdays = FindWrittenWeekdays(message.Text, weekdayMatcher);
        var gameDate = GameCalendar.FindGameDate(message.SentAt, writtenWeekdays);
        if (writtenWeekdays.Count > 1 && HasRegistrations(vote.Winner))
        {
            problems.Add($"several_days:{string.Join('|', writtenWeekdays)}");
        }

        return new ProcessingResult
        {
            Status = ChooseStatus(vote.Winner, problems),
            GameDate = gameDate,
            Answer = vote.Winner,
            Problems = problems,
            Agreement = vote.Agreement,
            Votes = vote.Votes,
            Calls = modelAnswers.Select(modelAnswer => modelAnswer.Call).ToList(),
        };
    }

    private static List<DayOfWeek> FindWrittenWeekdays(string text, AliasMatcher weekdayMatcher)
    {
        var weekdayIds = weekdayMatcher.Match(Text.StripMentions(text));
        return weekdayIds.Select(weekdayId => Enum.Parse<DayOfWeek>(weekdayId)).ToList();
    }

    private static bool HasRegistrations(ParsedMessage? answer)
    {
        if (answer is null) return false;
        return answer.ToRegistrations().Count > 0;
    }

    private static ProcessingStatus ChooseStatus(ParsedMessage? answer, List<string> problems)
    {
        if (answer is null) return ProcessingStatus.Failed;
        if (problems.Count > 0) return ProcessingStatus.NeedsReview;
        if (answer.ToRegistrations().Count == 0) return ProcessingStatus.NotRegistration;
        return ProcessingStatus.Processed;
    }
}
