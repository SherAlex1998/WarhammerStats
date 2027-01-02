using WarhammerStats.Api.Controllers.Responses.Accounts;
using WarhammerStats.Api.Repositories;

namespace WarhammerStats.Api.UseCases.Accounts;

public sealed class GetPlayerOptions
{
    private readonly AccountRepository _accounts;

    public GetPlayerOptions(AccountRepository accounts)
    {
        _accounts = accounts;
    }

    public async Task<List<PlayerOptionResponse>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var accounts = await _accounts.GetWithHiddenAsync(cancellationToken);

        return accounts
            .Select(account => new PlayerOptionResponse
            {
                Id = account.Id,
                Name = account.Name,
                IsRegistered = account.RegisteredAt is not null,
            })
            .ToList();
    }
}
