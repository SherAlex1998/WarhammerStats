using Microsoft.EntityFrameworkCore;

namespace WarhammerStats.Database.Accounts;

public sealed class PlayerAccounts
{
    private const string UnknownName = "Игрок";

    private readonly StatsDbContext _db;

    public PlayerAccounts(StatsDbContext db)
    {
        _db = db;
    }

    public async Task<long> FindOrAddAsync(
        string method, string externalId, string? nickname, string? name, CancellationToken cancellationToken)
    {
        var signIn = await _db.SignIns.SingleOrDefaultAsync(
            row => row.Method == method && row.ExternalId == externalId, cancellationToken);

        SignInEntity? hidden = null;
        if (nickname is not null) hidden = await TakeNicknameAsync(method, externalId, nickname, cancellationToken);

        if (signIn is null)
        {
            if (hidden is null) return await AddHiddenAsync(method, externalId, nickname, name, cancellationToken);

            hidden.ExternalId = externalId;
            signIn = hidden;
        }
        else if (hidden is not null)
        {
            await MergeAsync(hidden, signIn.AccountId, cancellationToken);
        }

        signIn.Nickname = nickname;
        await _db.SaveChangesAsync(cancellationToken);
        await RenameHiddenAsync(signIn.AccountId, name, cancellationToken);
        return signIn.AccountId;
    }

    public async Task<long> FindOrAddByNicknameAsync(string nickname, CancellationToken cancellationToken)
    {
        var signIn = await FindByNickname(SignInMethods.Telegram, nickname).FirstOrDefaultAsync(cancellationToken);
        if (signIn is not null) return signIn.AccountId;

        return await AddHiddenAsync(SignInMethods.Telegram, null, nickname, null, cancellationToken);
    }

    public async Task<List<long>> FindKnownAsync(
        string method, string? externalId, List<string> nicknames, CancellationToken cancellationToken)
    {
        var lowered = nicknames.Select(nickname => nickname.ToLowerInvariant()).ToList();

        return await _db.SignIns
            .Where(row => row.Method == method)
            .Where(row => (externalId != null && row.ExternalId == externalId)
                || (row.Nickname != null && lowered.Contains(row.Nickname.ToLower())))
            .Select(row => row.AccountId)
            .ToListAsync(cancellationToken);
    }

    private IQueryable<SignInEntity> FindByNickname(string method, string nickname)
    {
        var lowered = nickname.ToLowerInvariant();
        return _db.SignIns.Where(row => row.Method == method && row.Nickname != null && row.Nickname.ToLower() == lowered);
    }

    private async Task<SignInEntity?> TakeNicknameAsync(
        string method, string externalId, string nickname, CancellationToken cancellationToken)
    {
        SignInEntity? hidden = null;
        foreach (var signIn in await FindByNickname(method, nickname).ToListAsync(cancellationToken))
        {
            if (signIn.ExternalId is null) hidden = signIn;
            else if (signIn.ExternalId != externalId) signIn.Nickname = null;
        }
        return hidden;
    }

    private async Task MergeAsync(SignInEntity hidden, long accountId, CancellationToken cancellationToken)
    {
        await _db.GamePlayers
            .Where(row => row.AccountId == hidden.AccountId)
            .ExecuteUpdateAsync(update => update.SetProperty(row => row.AccountId, accountId), cancellationToken);

        _db.Entry(hidden).State = EntityState.Detached;
        await _db.Accounts.Where(row => row.Id == hidden.AccountId).ExecuteDeleteAsync(cancellationToken);
    }

    private async Task<long> AddHiddenAsync(
        string method, string? externalId, string? nickname, string? name, CancellationToken cancellationToken)
    {
        var shownName = PlayerName.Clean(name);
        if (shownName.Length == 0) shownName = nickname is null ? UnknownName : $"@{nickname}";

        var account = new AccountEntity { Name = shownName, NameKey = PlayerName.BuildKey(shownName) };
        _db.Accounts.Add(account);
        await _db.SaveChangesAsync(cancellationToken);

        _db.SignIns.Add(new SignInEntity { AccountId = account.Id, Method = method, ExternalId = externalId, Nickname = nickname });
        await _db.SaveChangesAsync(cancellationToken);
        return account.Id;
    }

    private async Task RenameHiddenAsync(long accountId, string? name, CancellationToken cancellationToken)
    {
        var shownName = PlayerName.Clean(name);
        if (shownName.Length == 0) return;

        var nameKey = PlayerName.BuildKey(shownName);
        await _db.Accounts
            .Where(row => row.Id == accountId && row.RegisteredAt == null)
            .ExecuteUpdateAsync(update => update
                .SetProperty(row => row.Name, shownName)
                .SetProperty(row => row.NameKey, nameKey), cancellationToken);
    }
}
