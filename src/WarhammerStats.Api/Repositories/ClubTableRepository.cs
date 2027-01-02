using Microsoft.EntityFrameworkCore;
using WarhammerStats.Database;
using WarhammerStats.Database.Club;

namespace WarhammerStats.Api.Repositories;

public sealed class ClubTableRepository
{
    private readonly StatsDbContext _db;

    public ClubTableRepository(StatsDbContext db)
    {
        _db = db;
    }

    public async Task<List<ClubTableEntity>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _db.ClubTables.AsNoTracking().OrderBy(row => row.Number).ToListAsync(cancellationToken);
    }

    public async Task<ClubTableEntity?> FindAsync(int number, CancellationToken cancellationToken)
    {
        return await _db.ClubTables.AsNoTracking().SingleOrDefaultAsync(row => row.Number == number, cancellationToken);
    }

    public async Task<bool> TryAddAsync(int number, CancellationToken cancellationToken)
    {
        try
        {
            _db.ClubTables.Add(new ClubTableEntity { Number = number });
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException e) when (DatabaseErrors.IsDuplicate(e))
        {
            _db.ChangeTracker.Clear();
            return false;
        }
    }

    public async Task<bool> TryHideAsync(int number, bool isHidden, CancellationToken cancellationToken)
    {
        var changedRows = await _db.ClubTables
            .Where(row => row.Number == number)
            .ExecuteUpdateAsync(update => update.SetProperty(row => row.IsHidden, isHidden), cancellationToken);

        return changedRows > 0;
    }

    public async Task ChangeImageAsync(int number, string imageFile, CancellationToken cancellationToken)
    {
        await _db.ClubTables
            .Where(row => row.Number == number)
            .ExecuteUpdateAsync(update => update.SetProperty(row => row.ImageFile, imageFile), cancellationToken);
    }
}
