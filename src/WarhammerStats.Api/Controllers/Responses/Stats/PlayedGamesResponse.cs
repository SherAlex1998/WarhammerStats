using WarhammerStats.Api.Controllers.Responses.Games;

namespace WarhammerStats.Api.Controllers.Responses.Stats;

public sealed record PlayedGamesResponse
{
    public required List<GameResponse> Games { get; init; }
    public required int GameCount { get; init; }
    public required int Page { get; init; }
    public required int PageCount { get; init; }
}
