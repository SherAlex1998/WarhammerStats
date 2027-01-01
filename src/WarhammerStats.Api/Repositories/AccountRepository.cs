using Microsoft.EntityFrameworkCore;
using Npgsql;
using WarhammerStats.Api.Models;
using WarhammerStats.Database;
using WarhammerStats.Database.Accounts;

namespace WarhammerStats.Api.Repositories;

public sealed class AccountRepository
{
    private readonly StatsDbContext _db;
    private readonly PlayerAccounts _playerAccounts;

    public AccountRepository(StatsDbContext db, PlayerAccounts playerAccounts)
    {
        _db = db;
        _playerAccounts = playerAccounts;
    }

    public async Task<AccountEntity?> FindAsync(long accountId, CancellationToken cancellationToken)
    {
        return await FindRegistered().SingleOrDefaultAsync(row => row.Id == accountId, cancellationToken);
    }

    public async Task<AccountEntity?> FindWithHiddenAsync(long accountId, CancellationToken cancellationToken)
    {
        return await _db.Accounts.AsNoTracking().SingleOrDefaultAsync(row => row.Id == accountId, cancellationToken);
    }

    public async Task<AccountEntity?> FindBySignInAsync(string method, string externalId, CancellationToken cancellationToken)
    {
        var accountIds = _db.SignIns
            .Where(row => row.Method == method && row.ExternalId == externalId)
            .Select(row => row.AccountId);

        return await FindRegistered().SingleOrDefaultAsync(row => accountIds.Contains(row.Id), cancellationToken);
    }

    public async Task<int> CountAsync(string? query, CancellationToken cancellationToken)
    {
        return await Search(query).CountAsync(cancellationToken);
    }

    public async Task<List<AccountEntity>> GetPageAsync(
        string? query, int page, int pageSize, CancellationToken cancellationToken)
    {
        return await Search(query)
            .OrderBy(row => row.NameKey)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<Dictionary<long, AccountEntity>> GetByIdsAsync(List<long> accountIds, CancellationToken cancellationToken)
    {
        return await _db.Accounts
            .AsNoTracking()
            .Where(row => accountIds.Contains(row.Id))
            .ToDictionaryAsync(row => row.Id, cancellationToken);
    }

    public async Task<List<AccountEntity>> GetWithHiddenAsync(CancellationToken cancellationToken)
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

    public async Task<long?> TryRegisterAsync(
        ExternalIdentity identity, AccountEntity profile, CancellationToken cancellationToken)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var accountId = await RefreshSignInAsync(identity, cancellationToken);
            await _db.Accounts
                .Where(row => row.Id == accountId && row.RegisteredAt == null)
                .ExecuteUpdateAsync(update => update
                    .SetProperty(row => row.Name, profile.Name)
                    .SetProperty(row => row.NameKey, profile.NameKey)
                    .SetProperty(row => row.ShowsNickname, profile.ShowsNickname)
                    .SetProperty(row => row.RegisteredAt, DateTime.UtcNow), cancellationToken);

            await transaction.CommitAsync(cancellationToken);
            return accountId;
        }
        catch (Exception e) when (DatabaseErrors.IsDuplicate(e))
        {
            _db.ChangeTracker.Clear();
            return null;
        }
    }

    public async Task<long> RefreshSignInAsync(ExternalIdentity identity, CancellationToken cancellationToken)
    {
        return await _playerAccounts.FindOrAddAsync(
            identity.Method, identity.ExternalId, identity.Nickname, identity.Name, cancellationToken);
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
                    .SetProperty(row => row.ShowsNickname, profile.ShowsNickname), cancellationToken);
            return true;
        }
        catch (PostgresException e) when (DatabaseErrors.IsDuplicate(e))
        {
            return false;
        }
    }

    public async Task<bool> TryChangeRoleAsync(long accountId, AccountRole role, CancellationToken cancellationToken)
    {
        var changedRows = await _db.Accounts
            .Where(row => row.Id == accountId && row.RegisteredAt != null)
            .ExecuteUpdateAsync(update => update.SetProperty(row => row.Role, role), cancellationToken);

        return changedRows > 0;
    }

    private IQueryable<AccountEntity> Search(string? query)
    {
        var accounts = FindRegistered();

        var text = PlayerName.Clean(query).ToLowerInvariant().TrimStart('@').Replace('ё', 'е');
        if (text.Length == 0) return accounts;

        var accountIds = _db.SignIns
            .Where(row => row.Nickname != null && row.Nickname.ToLower().Contains(text))
            .Select(row => row.AccountId);

        return accounts.Where(row => row.NameKey.Replace("ё", "е").Contains(text) || accountIds.Contains(row.Id));
    }

    private IQueryable<AccountEntity> FindRegistered()
    {
        return _db.Accounts.AsNoTracking().Where(row => row.RegisteredAt != null);
    }
}
