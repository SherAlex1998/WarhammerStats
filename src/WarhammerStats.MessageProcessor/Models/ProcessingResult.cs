namespace WarhammerStats.MessageProcessor.Models;

public enum ProcessingStatus
{
    Processed,

    NeedsReview,

    NotRegistration,

    TableTaken,

    Failed,
}

public sealed record ProcessingResult
{
    public required ProcessingStatus Status { get; init; }

    public required DateOnly GameDate { get; init; }

    public ParsedMessage? Answer { get; init; }

    public required List<string> Problems { get; init; }

    public List<int> RefusedTables { get; init; } = [];

    public required List<CallInfo> Calls { get; init; }
}
