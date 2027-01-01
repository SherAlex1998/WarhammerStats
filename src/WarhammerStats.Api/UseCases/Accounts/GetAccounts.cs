using WarhammerStats.Api.Controllers.Responses.Accounts;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;

namespace WarhammerStats.Api.UseCases.Accounts;

public sealed class GetAccounts
{
    private readonly AccountRepository _accounts;
    private readonly AccountResponseBuilder _responseBuilder;

    public GetAccounts(AccountRepository accounts, AccountResponseBuilder responseBuilder)
    {
        _accounts = accounts;
        _responseBuilder = responseBuilder;
    }

    public async Task<List<AccountResponse>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var accounts = await _accounts.GetAllAsync(cancellationToken);
        return await _responseBuilder.BuildAsync(accounts, cancellationToken);
    }
}
