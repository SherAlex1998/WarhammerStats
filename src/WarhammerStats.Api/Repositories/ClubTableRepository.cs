using Microsoft.EntityFrameworkCore;
using WarhammerStats.Database;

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
}
