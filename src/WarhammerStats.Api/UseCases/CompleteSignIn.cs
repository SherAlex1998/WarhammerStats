using WarhammerStats.Api.Models;
using WarhammerStats.Api.Repositories;

namespace WarhammerStats.Api.UseCases;

public sealed class CompleteSignIn
{
    private readonly AccountRepository _accounts;

    public CompleteSignIn(AccountRepository accounts)
    {
        _accounts = accounts;
    }

    public async Task<long?> ExecuteAsync(ExternalIdentity identity, CancellationToken cancellationToken)
    {
        var account = await _accounts.FindBySignInAsync(identity.Method, identity.ExternalId, cancellationToken);
        if (account is null) return null;

        await _accounts.UpdateNickAsync(identity.Method, identity.ExternalId, identity.Nick, cancellationToken);

        return account.Id;
    }
}
