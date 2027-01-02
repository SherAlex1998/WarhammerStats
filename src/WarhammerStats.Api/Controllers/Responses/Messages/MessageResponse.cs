using WarhammerStats.Api.Controllers.Responses.Games;
using WarhammerStats.Database.Messages;

namespace WarhammerStats.Api.Controllers.Responses.Messages;

public sealed record MessageResponse
{
    public required long Id { get; init; }
    public long? TelegramMessageId { get; init; }
    public long? AuthorTelegramId { get; init; }
    public string? AuthorName { get; init; }
    public string? AuthorUsername { get; init; }
    public DateTime? SentAt { get; init; }
    public required string Text { get; init; }

    public required MessageStatus Status { get; init; }

    public required List<string> Problems { get; init; }

    public string? Error { get; init; }

    public required bool IsCorrected { get; init; }

    public required List<GameResponse> Registrations { get; init; }
}
