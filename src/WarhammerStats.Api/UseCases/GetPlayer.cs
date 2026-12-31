using WarhammerStats.Api.Controllers.Responses;

namespace WarhammerStats.Api.UseCases;

public sealed class GetPlayer
{
    private readonly GetAccount _getAccount;

    public GetPlayer(GetAccount getAccount)
    {
        _getAccount = getAccount;
    }

    public async Task<PlayerProfileResponse?> ExecuteAsync(long accountId, CancellationToken cancellationToken)
    {
        var account = await _getAccount.ExecuteAsync(accountId, cancellationToken);
        if (account is null) return null;

        return new PlayerProfileResponse
        {
            Id = account.Id,
            Name = account.Name,
            SignIns = account.ShowsNick ? account.SignIns : [],
        };
    }
}
