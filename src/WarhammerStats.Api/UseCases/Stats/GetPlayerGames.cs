using WarhammerStats.Api.Controllers.Responses.Stats;
using WarhammerStats.Api.Models;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services.Stats;

namespace WarhammerStats.Api.UseCases.Stats;

public sealed class GetPlayerGames
{
    private readonly AccountRepository _accounts;
    private readonly PlayedGameLoader _gameLoader;
    private readonly GamePages _pages;

    public GetPlayerGames(AccountRepository accounts, PlayedGameLoader gameLoader, GamePages pages)
    {
        _accounts = accounts;
        _gameLoader = gameLoader;
        _pages = pages;
    }

    public async Task<PlayedGamesResponse?> ExecuteAsync(long accountId, int page, CancellationToken cancellationToken)
    {
        var account = await _accounts.FindAsync(accountId, cancellationToken);
        if (account is null) return null;

        var games = await _gameLoader.LoadAsync(new PlayedGameFilter { AccountId = accountId }, cancellationToken);
        return await _pages.BuildAsync(games, page, false, cancellationToken);
    }
}
