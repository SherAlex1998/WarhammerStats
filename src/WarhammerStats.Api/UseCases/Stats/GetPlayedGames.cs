using WarhammerStats.Api.Controllers.Requests.Stats;
using WarhammerStats.Api.Controllers.Responses.Stats;
using WarhammerStats.Api.Models;
using WarhammerStats.Api.Services.Stats;

namespace WarhammerStats.Api.UseCases.Stats;

public sealed class GetPlayedGames
{
    private readonly PlayedGameLoader _gameLoader;
    private readonly GameSearch _search;
    private readonly GamePages _pages;

    public GetPlayedGames(PlayedGameLoader gameLoader, GameSearch search, GamePages pages)
    {
        _gameLoader = gameLoader;
        _search = search;
        _pages = pages;
    }

    public async Task<PlayedGamesResponse> ExecuteAsync(
        PlayedGamesRequest request, bool isGuest, CancellationToken cancellationToken)
    {
        var filter = new PlayedGameFilter { From = request.From, To = request.To };
        var games = await _gameLoader.LoadAsync(filter, cancellationToken);
        var foundGames = await _search.FindAsync(games, request.Query, isGuest, cancellationToken);
        return await _pages.BuildAsync(foundGames, request.Page, isGuest, cancellationToken);
    }
}
