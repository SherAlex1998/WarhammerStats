namespace WarhammerStats.MessageProcessor.Models;

public enum ProcessingStatus
{
    Processed,

    NeedsReview,

    NotRegistration,

    Failed,
}

public sealed record ProcessingResult
{
    public required ProcessingStatus Status { get; init; }

    public required DateOnly GameDate { get; init; }

    public ParsedMessage? Answer { get; init; }

    public required List<string> Problems { get; init; }

    public required int Agreement { get; init; }
    public required int Votes { get; init; }

    public required List<CallInfo> Calls { get; init; }

    public List<Registration> GetRegistrations()
    {
        if (Answer is null) return [];
        return Answer.ToRegistrations();
    }
}
