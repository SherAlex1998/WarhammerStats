using WarhammerStats.Database;

namespace WarhammerStats.Api.Controllers.Responses;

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

    public required List<RegistrationResponse> Registrations { get; init; }
}

public sealed record RegistrationResponse
{
    public required DateOnly GameDate { get; init; }
    public int? TableNumber { get; init; }
    public string? SystemId { get; init; }
    public string? SystemName { get; init; }
    public int? Points { get; init; }
    public int? OpponentsNeeded { get; init; }
    public required List<PlayerResponse> Players { get; init; }
}

public sealed record PlayerResponse
{
    public required string Name { get; init; }

    public int? Side { get; init; }

    public string? FactionId { get; init; }
    public string? FactionName { get; init; }

    public string? FactionQuote { get; init; }
}
