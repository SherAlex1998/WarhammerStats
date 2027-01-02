using WarhammerStats.Api.Controllers.Responses.Games;
using WarhammerStats.Database.Games;
using WarhammerStats.TelegramBot;
using WarhammerStats.TelegramBot.Models;

namespace WarhammerStats.Api.Services;

public sealed class GameAnnouncer
{
    private readonly GameResponseBuilder _responseBuilder;
    private readonly GroupMessenger _groupMessenger;

    public GameAnnouncer(GameResponseBuilder responseBuilder, GroupMessenger groupMessenger)
    {
        _responseBuilder = responseBuilder;
        _groupMessenger = groupMessenger;
    }

    public async Task AnnounceNewGameAsync(GameEntity game, CancellationToken cancellationToken)
    {
        await _groupMessenger.SendNewGameAsync(await BuildClubGameAsync(game, cancellationToken));
    }

    public async Task AnnounceCancelledGameAsync(GameEntity game, CancellationToken cancellationToken)
    {
        await _groupMessenger.SendCancelledGameAsync(await BuildClubGameAsync(game, cancellationToken));
    }

    private async Task<ClubGame> BuildClubGameAsync(GameEntity game, CancellationToken cancellationToken)
    {
        var responses = await _responseBuilder.BuildAsync([game], cancellationToken);
        var response = responses.Single();

        return new ClubGame
        {
            GameDate = response.GameDate,
            TableNumber = response.TableNumber,
            SystemName = response.SystemName,
            Points = response.Points,
            Players = response.Players.Select(player => ToClubGamePlayer(player)).ToList(),
        };
    }

    private static ClubGamePlayer ToClubGamePlayer(PlayerResponse player)
    {
        return new ClubGamePlayer { Name = player.Name, Side = player.Side, FactionName = player.FactionName };
    }
}
