namespace WarhammerStats.MessageProcessor.Models;

public sealed record IncomingMessage
{
    public required string Text { get; init; }

    public required DateTime SentAt { get; init; }

    public long? TelegramMessageId { get; init; }
    public string? AuthorUsername { get; init; }
}
