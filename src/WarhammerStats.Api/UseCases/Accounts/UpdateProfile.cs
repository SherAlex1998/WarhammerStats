using WarhammerStats.Api.Controllers.Requests.Accounts;
using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;
using WarhammerStats.Database.Accounts;

namespace WarhammerStats.Api.UseCases.Accounts;

public sealed class UpdateProfile
{
    private readonly AccountRepository _accounts;

    public UpdateProfile(AccountRepository accounts)
    {
        _accounts = accounts;
    }

    public async Task<SaveAccountOutcome> ExecuteAsync(
        long accountId, ProfileRequest request, CancellationToken cancellationToken)
    {
        var name = PlayerName.Clean(request.Name);
        var profile = new AccountEntity
        {
            Id = accountId,
            Name = name,
            NameKey = PlayerName.BuildKey(name),
            ShowsNickname = request.ShowsNickname,
        };

        var isUpdated = await _accounts.TryUpdateProfileAsync(profile, cancellationToken);
        return isUpdated ? SaveAccountOutcome.Done : SaveAccountOutcome.NameTaken;
    }
}
