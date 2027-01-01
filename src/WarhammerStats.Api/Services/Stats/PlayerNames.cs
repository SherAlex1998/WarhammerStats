using WarhammerStats.Api.Controllers.Responses.Stats;
using WarhammerStats.Api.Repositories;

namespace WarhammerStats.Api.Services.Stats;

public sealed class PlayerNames
{
    private readonly AccountRepository _accounts;

    public PlayerNames(AccountRepository accounts)
    {
        _accounts = accounts;
    }

    public async Task<Dictionary<long, PlayerNameResponse>> GetAsync(
        List<long> accountIds, bool isGuest, CancellationToken cancellationToken)
    {
        var accounts = await _accounts.GetByIdsAsync(accountIds, cancellationToken);

        var names = new Dictionary<long, PlayerNameResponse>();
        foreach (var account in accounts.Values)
        {
            var isRegistered = account.RegisteredAt is not null;
            names[account.Id] = new PlayerNameResponse
            {
                AccountId = account.Id,
                Name = isGuest && !isRegistered ? "" : account.Name,
                IsRegistered = isRegistered,
            };
        }
        return names;
    }
}
