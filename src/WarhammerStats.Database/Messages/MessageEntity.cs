namespace WarhammerStats.Database.Messages;

public sealed class MessageEntity
{
    public long Id { get; set; }

    public long? TelegramMessageId { get; set; }

    public long? AuthorTelegramId { get; set; }

    public string? AuthorName { get; set; }

    public string? AuthorUsername { get; set; }

    public DateTime? SentAt { get; set; }
    public string Text { get; set; } = "";

    public MessageStatus Status { get; set; }

    public int Attempts { get; set; }

    public List<string> Problems { get; set; } = [];

    public string? ModelAnswers { get; set; }

    public string? Error { get; set; }

    public DateTime ReceivedAt { get; set; }
    public DateTime? ProcessingStartedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
}
