namespace WarhammerStats.Api.Controllers.Responses.Games;

public sealed record PlayerResponse
{
    public required long? AccountId { get; init; }
    public required string Name { get; init; }
    public required bool IsRegistered { get; init; }

    public required int? Side { get; init; }

    public required string? FactionId { get; init; }
    public required string? FactionName { get; init; }

    public required string? FactionQuote { get; init; }
}
