using System.ComponentModel.DataAnnotations;

namespace WarhammerStats.Api.Controllers.Requests.Messages;

public sealed record ReceiveMessageRequest
{
    [Range(1, long.MaxValue)]
    public required long TelegramMessageId { get; init; }

    public long? AuthorTelegramId { get; init; }

    public string? AuthorName { get; init; }

    public string? AuthorUsername { get; init; }

    public DateTimeOffset? SentAt { get; init; }

    [Required]
    public required string Text { get; init; }
}
