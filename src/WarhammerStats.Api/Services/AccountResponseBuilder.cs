using WarhammerStats.Api.Controllers.Responses;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Database;

namespace WarhammerStats.Api.Services;

public sealed class AccountResponseBuilder
{
    private readonly AccountRepository _accounts;

    public AccountResponseBuilder(AccountRepository accounts)
    {
        _accounts = accounts;
    }

    public async Task<List<AccountResponse>> BuildAsync(List<AccountEntity> accounts, CancellationToken cancellationToken)
    {
        var accountIds = accounts.Select(account => account.Id).ToList();
        var signIns = await _accounts.GetSignInsAsync(accountIds, cancellationToken);
        var signInsByAccount = signIns.ToLookup(signIn => signIn.AccountId, signIn => ToSignInResponse(signIn));

        return accounts
            .Select(account => new AccountResponse
            {
                Id = account.Id,
                Name = account.Name,
                ShowsNick = account.ShowsNick,
                Role = account.Role,
                Permissions = RolePermissions.Of(account.Role),
                SignIns = signInsByAccount[account.Id].ToList(),
            })
            .ToList();
    }

    private static SignInResponse ToSignInResponse(SignInEntity row)
    {
        return new SignInResponse { Method = row.Method, Nick = row.Nick };
    }
}
