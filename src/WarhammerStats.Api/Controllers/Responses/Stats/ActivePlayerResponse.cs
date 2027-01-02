namespace WarhammerStats.Api.Controllers.Responses.Stats;

public sealed record ActivePlayerResponse
{
    public required PlayerNameResponse Player { get; init; }
    public required int GameCount { get; init; }
    public required string? FavouriteFactionId { get; init; }
}
