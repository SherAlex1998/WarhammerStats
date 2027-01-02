using WarhammerStats.Api.Controllers.Responses.Accounts;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Database.Accounts;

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

        var responses = new List<AccountResponse>();
        foreach (var account in accounts)
        {
            var accountSignIns = signIns
                .Where(signIn => signIn.AccountId == account.Id)
                .Select(signIn => ToSignInResponse(signIn))
                .ToList();
            responses.Add(ToAccountResponse(account, accountSignIns));
        }
        return responses;
    }

    private static AccountResponse ToAccountResponse(AccountEntity row, List<SignInResponse> signIns)
    {
        return new AccountResponse
        {
            Id = row.Id,
            Name = row.Name,
            ShowsNickname = row.ShowsNickname,
            Role = row.Role,
            Permissions = RolePermissions.Of(row.Role),
            SignIns = signIns,
        };
    }

    private static SignInResponse ToSignInResponse(SignInEntity row)
    {
        return new SignInResponse { Method = row.Method, Nickname = row.Nickname };
    }
}
