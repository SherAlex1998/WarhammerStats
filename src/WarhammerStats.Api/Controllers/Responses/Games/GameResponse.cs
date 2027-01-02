namespace WarhammerStats.Api.Controllers.Responses.Games;

public sealed record GameResponse
{
    public required long Id { get; init; }
    public required long? CreatedByAccountId { get; init; }
    public required DateOnly GameDate { get; init; }
    public required int? TableNumber { get; init; }
    public required string? SystemId { get; init; }
    public required string? SystemName { get; init; }
    public required int? Points { get; init; }
    public required int? OpponentsNeeded { get; init; }
    public required List<PlayerResponse> Players { get; init; }
}
