using WarhammerStats.Api.Controllers.Responses.Games;
using WarhammerStats.Api.Controllers.Responses.Stats;
using WarhammerStats.Api.Models;

namespace WarhammerStats.Api.Services.Stats;

public sealed class GamePages
{
    private const int GamesPerPage = 20;

    private readonly GameResponseBuilder _responseBuilder;

    public GamePages(GameResponseBuilder responseBuilder)
    {
        _responseBuilder = responseBuilder;
    }

    public async Task<PlayedGamesResponse> BuildAsync(
        List<PlayedGame> games, int requestedPage, bool isGuest, CancellationToken cancellationToken)
    {
        var pages = SplitByDays(games);
        var page = Math.Clamp(requestedPage, 1, pages.Count);
        var pageGames = pages[page - 1].Select(game => game.Game).ToList();

        var responses = await _responseBuilder.BuildAsync(pageGames, cancellationToken);
        if (isGuest) responses = responses.Select(game => HideUnregistered(game)).ToList();

        return new PlayedGamesResponse
        {
            Games = responses,
            GameCount = games.Count,
            Page = page,
            PageCount = pages.Count,
        };
    }

    private static GameResponse HideUnregistered(GameResponse game)
    {
        var players = game.Players
            .Select(player => player.IsRegistered ? player : player with { Name = "" })
            .ToList();
        return game with { Players = players };
    }

    private static List<List<PlayedGame>> SplitByDays(List<PlayedGame> games)
    {
        var page = new List<PlayedGame>();
        var pages = new List<List<PlayedGame>> { page };
        foreach (var game in games)
        {
            var isNewDay = page.Count > 0 && page.Last().Game.GameDate != game.Game.GameDate;
            if (isNewDay && page.Count >= GamesPerPage)
            {
                page = [];
                pages.Add(page);
            }
            page.Add(game);
        }
        return pages;
    }
}
