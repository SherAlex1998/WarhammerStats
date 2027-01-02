using WarhammerStats.Api.Controllers.Responses.Accounts;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;

namespace WarhammerStats.Api.UseCases.Accounts;

public sealed class GetAccount
{
    private readonly AccountRepository _accounts;
    private readonly AccountResponseBuilder _responseBuilder;

    public GetAccount(AccountRepository accounts, AccountResponseBuilder responseBuilder)
    {
        _accounts = accounts;
        _responseBuilder = responseBuilder;
    }

    public async Task<AccountResponse?> ExecuteAsync(long accountId, CancellationToken cancellationToken)
    {
        var account = await _accounts.FindAsync(accountId, cancellationToken);
        if (account is null) return null;

        var responses = await _responseBuilder.BuildAsync([account], cancellationToken);
        return responses.Single();
    }
}
