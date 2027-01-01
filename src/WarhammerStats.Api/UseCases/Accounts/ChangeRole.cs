using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Database.Accounts;

namespace WarhammerStats.Api.UseCases.Accounts;

public sealed class ChangeRole
{
    private readonly AccountRepository _accounts;
    private readonly ILogger<ChangeRole> _logger;

    public ChangeRole(AccountRepository accounts, ILogger<ChangeRole> logger)
    {
        _accounts = accounts;
        _logger = logger;
    }

    public async Task<ChangeRoleOutcome> ExecuteAsync(
        long adminId, long accountId, AccountRole role, CancellationToken cancellationToken)
    {
        if (adminId == accountId) return ChangeRoleOutcome.OwnRole;

        var isChanged = await _accounts.TryChangeRoleAsync(accountId, role, cancellationToken);
        if (!isChanged) return ChangeRoleOutcome.AccountNotFound;

        _logger.LogInformation("Account {Id}: role changed to {Role} by account {AdminId}", accountId, role, adminId);
        return ChangeRoleOutcome.Done;
    }
}
