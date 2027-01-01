using WarhammerStats.Api.Controllers.Responses.Stats;
using WarhammerStats.Api.Models;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services.Stats;

namespace WarhammerStats.Api.UseCases.Stats;

public sealed class GetPlayerStats
{
    private readonly AccountRepository _accounts;
    private readonly PlayedGameLoader _gameLoader;
    private readonly PlayerNames _playerNames;

    public GetPlayerStats(AccountRepository accounts, PlayedGameLoader gameLoader, PlayerNames playerNames)
    {
        _accounts = accounts;
        _gameLoader = gameLoader;
        _playerNames = playerNames;
    }

    public async Task<PlayerStatsResponse?> ExecuteAsync(long accountId, CancellationToken cancellationToken)
    {
        var account = await _accounts.FindAsync(accountId, cancellationToken);
        if (account is null) return null;

        var games = await _gameLoader.LoadAsync(new PlayedGameFilter { AccountId = accountId }, cancellationToken);
        return new PlayerStatsResponse
        {
            GameCount = games.Count,
            FavouriteFactionId = StatsCalculator.FindFavouriteFaction(games, accountId),
            FrequentRival = await FindRivalAsync(games, accountId, cancellationToken),
        };
    }

    private async Task<PlayerNameResponse?> FindRivalAsync(
        List<PlayedGame> games, long accountId, CancellationToken cancellationToken)
    {
        var rivalId = StatsCalculator.FindFrequentRival(games, accountId);
        if (rivalId is null) return null;

        var names = await _playerNames.GetAsync([rivalId.Value], false, cancellationToken);
        return names[rivalId.Value];
    }
}
