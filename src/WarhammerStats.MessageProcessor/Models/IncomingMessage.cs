namespace WarhammerStats.MessageProcessor.Models;

public sealed record IncomingMessage
{
    public required string Text { get; init; }

    public required DateTime SentAt { get; init; }

    public required bool HasAuthor { get; init; }
}
