namespace WarhammerStats.Api.Controllers.Responses.Stats;

public sealed record PlayerStatsResponse
{
    public required int GameCount { get; init; }
    public required string? FavouriteFactionId { get; init; }
    public required PlayerNameResponse? FrequentRival { get; init; }
}
