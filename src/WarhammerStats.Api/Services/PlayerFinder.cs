using System.Text.RegularExpressions;
using WarhammerStats.Api.Controllers.Requests.Games;
using WarhammerStats.Api.Controllers.Requests.Messages;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Database.Accounts;
using WarhammerStats.Database.Games;

namespace WarhammerStats.Api.Services;

public sealed partial class PlayerFinder
{
    private readonly AccountRepository _accounts;
    private readonly PlayerAccounts _playerAccounts;

    public PlayerFinder(AccountRepository accounts, PlayerAccounts playerAccounts)
    {
        _accounts = accounts;
        _playerAccounts = playerAccounts;
    }

    public async Task<List<GamePlayerEntity>?> FindAsync(
        List<PlayerRequest> requests, int side, CancellationToken cancellationToken)
    {
        var players = new List<GamePlayerEntity>();
        foreach (var request in requests)
        {
            var account = await FindAccountAsync(request, cancellationToken);
            if (account is null) return null;

            players.Add(new GamePlayerEntity
            {
                AccountId = account.Id,
                Name = account.Name,
                Side = side,
                FactionId = request.FactionId,
            });
        }
        return players;
    }

    public async Task<List<GamePlayerEntity>?> FindCorrectedAsync(
        List<CorrectPlayerRequest> requests, int side, bool hasAuthor, CancellationToken cancellationToken)
    {
        var players = new List<GamePlayerEntity>();
        foreach (var request in requests)
        {
            var player = new GamePlayerEntity { Side = side, FactionId = request.FactionId };
            if (request.AccountId is null)
            {
                player.Name = (request.Name ?? "").Trim();
                if (!CanBeLinked(player.Name, hasAuthor)) return null;
            }
            else
            {
                var account = await _accounts.FindWithHiddenAsync(request.AccountId.Value, cancellationToken);
                if (account is null) return null;

                player.AccountId = account.Id;
                player.Name = account.Name;
            }
            players.Add(player);
        }
        return players;
    }

    private static bool CanBeLinked(string name, bool hasAuthor)
    {
        if (GameBooking.IsAuthor(name)) return hasAuthor;
        if (!GameBooking.IsNickname(name)) return false;
        return NicknameRe().IsMatch(name.TrimStart('@'));
    }

    private async Task<AccountEntity?> FindAccountAsync(PlayerRequest request, CancellationToken cancellationToken)
    {
        var accountId = request.AccountId;
        if (accountId is null)
        {
            var nickname = (request.Nickname ?? "").Trim().TrimStart('@');
            if (!NicknameRe().IsMatch(nickname)) return null;

            accountId = await _playerAccounts.FindOrAddByNicknameAsync(nickname, cancellationToken);
        }

        return await _accounts.FindWithHiddenAsync(accountId.Value, cancellationToken);
    }

    [GeneratedRegex("^[A-Za-z0-9_]{3,32}$")] private static partial Regex NicknameRe();
}
