using WarhammerStats.Api.Controllers.Requests.Accounts;
using WarhammerStats.Api.Models;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;
using WarhammerStats.Database.Accounts;

namespace WarhammerStats.Api.UseCases.Accounts;

public sealed class RegisterAccount
{
    private readonly AccountRepository _accounts;
    private readonly CompleteSignIn _completeSignIn;
    private readonly ILogger<RegisterAccount> _logger;

    public RegisterAccount(AccountRepository accounts, CompleteSignIn completeSignIn, ILogger<RegisterAccount> logger)
    {
        _accounts = accounts;
        _completeSignIn = completeSignIn;
        _logger = logger;
    }

    public async Task<long?> ExecuteAsync(
        ExternalIdentity identity, ProfileRequest request, CancellationToken cancellationToken)
    {
        var existingId = await _completeSignIn.ExecuteAsync(identity, cancellationToken);
        if (existingId is not null) return existingId;

        var name = PlayerName.Clean(request.Name);
        var profile = new AccountEntity
        {
            Name = name,
            NameKey = PlayerName.BuildKey(name),
            ShowsNickname = request.ShowsNickname,
        };

        var accountId = await _accounts.TryRegisterAsync(identity, profile, cancellationToken);
        if (accountId is null) return await _completeSignIn.ExecuteAsync(identity, cancellationToken);

        _logger.LogInformation("Account {Id} registered through {Method}", accountId, identity.Method);
        return accountId;
    }
}
