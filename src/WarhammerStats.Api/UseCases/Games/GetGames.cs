using WarhammerStats.Api.Controllers.Responses.Games;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;
using WarhammerStats.Database.Games;

namespace WarhammerStats.Api.UseCases.Games;

public sealed class GetGames
{
    private readonly GameRepository _games;
    private readonly GameResponseBuilder _responseBuilder;

    public GetGames(GameRepository games, GameResponseBuilder responseBuilder)
    {
        _games = games;
        _responseBuilder = responseBuilder;
    }

    public async Task<List<GameResponse>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var games = await _games.GetFromDateAsync(ClubCalendar.GetToday(), GameStatus.Active, cancellationToken);
        return await _responseBuilder.BuildAsync(games, cancellationToken);
    }
}
