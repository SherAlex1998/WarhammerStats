namespace WarhammerStats.Database;

public enum MessageStatus
{
    Received,
    Processing,
    Processed,
    NeedsReview,
    NotRegistration,
    Failed,
    Confirmed,
    Rejected,
}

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

public sealed class RegistrationEntity
{
    public long Id { get; set; }
    public long MessageId { get; set; }

    public DateOnly GameDate { get; set; }

    public int? TableNumber { get; set; }
    public string? SystemId { get; set; }

    public int? Points { get; set; }
    public int? OpponentsNeeded { get; set; }
}

public sealed class RegistrationPlayerEntity
{
    public long Id { get; set; }
    public long RegistrationId { get; set; }

    public string Name { get; set; } = "";

    public int? Side { get; set; }

    public string? FactionId { get; set; }

    public string? FactionQuote { get; set; }
}
