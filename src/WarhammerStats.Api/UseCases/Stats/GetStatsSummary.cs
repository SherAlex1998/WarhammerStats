using WarhammerStats.Api.Controllers.Requests.Stats;
using WarhammerStats.Api.Controllers.Responses.Stats;
using WarhammerStats.Api.Models;
using WarhammerStats.Api.Services.Stats;

namespace WarhammerStats.Api.UseCases.Stats;

public sealed class GetStatsSummary
{
    private const int TopSize = 8;

    private readonly PlayedGameLoader _gameLoader;
    private readonly PlayerNames _playerNames;

    public GetStatsSummary(PlayedGameLoader gameLoader, PlayerNames playerNames)
    {
        _gameLoader = gameLoader;
        _playerNames = playerNames;
    }

    public async Task<StatsSummaryResponse> ExecuteAsync(
        StatsSummaryRequest request, bool isGuest, CancellationToken cancellationToken)
    {
        var filter = new PlayedGameFilter { SystemId = request.SystemId, From = request.From, To = request.To };
        var games = await _gameLoader.LoadAsync(filter, cancellationToken);

        return new StatsSummaryResponse
        {
            GameCount = games.Count,
            PlayerCount = StatsCalculator.CountGamesByAccount(games).ItemCount,
            ParticipantCount = games.Sum(game => game.Players.Count),
            Factions = StatsCalculator.CountFactions(games),
            Matchups = StatsCalculator.CountMatchups(games),
            GameDays = StatsCalculator.CountByGameDay(games),
            ActivePlayers = await FindActivePlayersAsync(games, isGuest, cancellationToken),
            Rivals = await FindRivalsAsync(games, isGuest, cancellationToken),
        };
    }

    private async Task<List<ActivePlayerResponse>> FindActivePlayersAsync(
        List<PlayedGame> games, bool isGuest, CancellationToken cancellationToken)
    {
        var gameCounts = StatsCalculator.CountGamesByAccount(games);
        var accountIds = gameCounts.GetMostFrequent().Take(TopSize).ToList();
        var names = await _playerNames.GetAsync(accountIds, isGuest, cancellationToken);

        return accountIds
            .Select(accountId => new ActivePlayerResponse
            {
                Player = names[accountId],
                GameCount = gameCounts.GetCount(accountId),
                FavouriteFactionId = StatsCalculator.FindFavouriteFaction(games, accountId),
            })
            .ToList();
    }

    private async Task<List<RivalsResponse>> FindRivalsAsync(
        List<PlayedGame> games, bool isGuest, CancellationToken cancellationToken)
    {
        var gameCounts = StatsCalculator.CountGamesByRivals(games);
        var pairs = gameCounts.GetMostFrequent().Take(TopSize).ToList();

        var accountIds = new List<long>();
        foreach (var pair in pairs)
        {
            accountIds.Add(pair.First);
            accountIds.Add(pair.Second);
        }
        var names = await _playerNames.GetAsync(accountIds, isGuest, cancellationToken);

        return pairs
            .Select(pair => new RivalsResponse
            {
                First = names[pair.First],
                Second = names[pair.Second],
                GameCount = gameCounts.GetCount(pair),
            })
            .ToList();
    }
}
