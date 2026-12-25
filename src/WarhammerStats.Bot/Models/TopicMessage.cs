namespace WarhammerStats.Bot.Models;

public sealed record TopicMessage
{
    public required long TelegramMessageId { get; init; }

    public long? AuthorTelegramId { get; init; }

    public string? AuthorName { get; init; }

    public string? AuthorUsername { get; init; }

    public required DateTime SentAt { get; init; }
    public required string Text { get; init; }
}
