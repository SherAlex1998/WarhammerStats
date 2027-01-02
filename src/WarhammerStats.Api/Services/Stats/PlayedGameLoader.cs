using WarhammerStats.Api.Models;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Database.Games;

namespace WarhammerStats.Api.Services.Stats;

public sealed class PlayedGameLoader
{
    private readonly GameRepository _games;

    public PlayedGameLoader(GameRepository games)
    {
        _games = games;
    }

    public async Task<List<PlayedGame>> LoadAsync(PlayedGameFilter filter, CancellationToken cancellationToken)
    {
        var games = await _games.GetPlayedAsync(filter, ClubCalendar.GetToday(), cancellationToken);

        var playersByGameId = new Dictionary<long, List<GamePlayerEntity>>();
        foreach (var game in games)
        {
            playersByGameId[game.Id] = [];
        }
        foreach (var player in await _games.GetPlayersAsync(playersByGameId.Keys.ToList(), cancellationToken))
        {
            playersByGameId[player.GameId].Add(player);
        }

        return games
            .Select(game => new PlayedGame { Game = game, Players = playersByGameId[game.Id] })
            .ToList();
    }
}
