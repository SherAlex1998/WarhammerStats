using WarhammerStats.Api.Controllers.Requests;
using WarhammerStats.Api.Models;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;
using WarhammerStats.Database;

namespace WarhammerStats.Api.UseCases;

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
        var account = new AccountEntity
        {
            Name = name,
            NameKey = PlayerName.BuildKey(name),
            ShowsNick = request.ShowsNick,
            Role = AccountRole.User,
        };
        var signIn = new SignInEntity
        {
            Method = identity.Method,
            ExternalId = identity.ExternalId,
            Nick = identity.Nick,
        };

        var isAdded = await _accounts.TryAddAsync(account, signIn, cancellationToken);
        if (!isAdded) return await _completeSignIn.ExecuteAsync(identity, cancellationToken);

        _logger.LogInformation("Account {Id} registered through {Method}", account.Id, signIn.Method);
        return account.Id;
    }
}
