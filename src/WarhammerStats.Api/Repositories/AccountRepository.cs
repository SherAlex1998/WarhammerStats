using Microsoft.EntityFrameworkCore;
using Npgsql;
using WarhammerStats.Database;

namespace WarhammerStats.Api.Repositories;

public sealed class AccountRepository
{
    private readonly StatsDbContext _db;

    public AccountRepository(StatsDbContext db)
    {
        _db = db;
    }

    public async Task<AccountEntity?> FindAsync(long accountId, CancellationToken cancellationToken)
    {
        return await _db.Accounts.AsNoTracking().SingleOrDefaultAsync(row => row.Id == accountId, cancellationToken);
    }

    public async Task<AccountEntity?> FindBySignInAsync(string method, string externalId, CancellationToken cancellationToken)
    {
        var accountIds = _db.SignIns
            .Where(row => row.Method == method && row.ExternalId == externalId)
            .Select(row => row.AccountId);

        return await _db.Accounts
            .AsNoTracking()
            .SingleOrDefaultAsync(row => accountIds.Contains(row.Id), cancellationToken);
    }

    public async Task<List<AccountEntity>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _db.Accounts.AsNoTracking().OrderBy(row => row.NameKey).ToListAsync(cancellationToken);
    }

    public async Task<List<SignInEntity>> GetSignInsAsync(List<long> accountIds, CancellationToken cancellationToken)
    {
        return await _db.SignIns
            .AsNoTracking()
            .Where(row => accountIds.Contains(row.AccountId))
            .OrderBy(row => row.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> TryAddAsync(AccountEntity account, SignInEntity signIn, CancellationToken cancellationToken)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            _db.Accounts.Add(account);
            await _db.SaveChangesAsync(cancellationToken);

            signIn.AccountId = account.Id;
            _db.SignIns.Add(signIn);
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException e) when (IsDuplicate(e))
        {
            _db.ChangeTracker.Clear();
            return false;
        }

        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<bool> TryUpdateProfileAsync(AccountEntity profile, CancellationToken cancellationToken)
    {
        try
        {
            await _db.Accounts
                .Where(row => row.Id == profile.Id)
                .ExecuteUpdateAsync(update => update
                    .SetProperty(row => row.Name, profile.Name)
                    .SetProperty(row => row.NameKey, profile.NameKey)
                    .SetProperty(row => row.ShowsNick, profile.ShowsNick), cancellationToken);
            return true;
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return false;
        }
    }

    public async Task UpdateNickAsync(string method, string externalId, string? nick, CancellationToken cancellationToken)
    {
        await _db.SignIns
            .Where(row => row.Method == method && row.ExternalId == externalId)
            .ExecuteUpdateAsync(update => update.SetProperty(row => row.Nick, nick), cancellationToken);
    }

    public async Task<bool> TryChangeRoleAsync(long accountId, AccountRole role, CancellationToken cancellationToken)
    {
        var changedRows = await _db.Accounts
            .Where(row => row.Id == accountId)
            .ExecuteUpdateAsync(update => update.SetProperty(row => row.Role, role), cancellationToken);

        return changedRows > 0;
    }

    private static bool IsDuplicate(DbUpdateException exception)
    {
        return exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
    }
}
