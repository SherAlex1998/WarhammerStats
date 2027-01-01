using Microsoft.EntityFrameworkCore;
using WarhammerStats.Database;
using WarhammerStats.Database.ReferenceData;

namespace WarhammerStats.Api.Repositories;

public sealed class ReferenceDataRepository
{
    private readonly StatsDbContext _db;

    public ReferenceDataRepository(StatsDbContext db)
    {
        _db = db;
    }

    public async Task<Dictionary<string, string>> GetSystemNamesByIdAsync(CancellationToken cancellationToken)
    {
        return await _db.GameSystems.ToDictionaryAsync(row => row.Id, row => row.Name, cancellationToken);
    }

    public async Task<List<GameSystemEntity>> GetSystemsAsync(CancellationToken cancellationToken)
    {
        return await _db.GameSystems.AsNoTracking().OrderBy(row => row.SortOrder).ToListAsync(cancellationToken);
    }

    public async Task<GameSystemEntity?> FindSystemAsync(string systemId, CancellationToken cancellationToken)
    {
        return await _db.GameSystems.AsNoTracking().SingleOrDefaultAsync(row => row.Id == systemId, cancellationToken);
    }

    public async Task<List<string>> GetGameWeekdayIdsAsync(CancellationToken cancellationToken)
    {
        return await _db.GameWeekdays.Select(row => row.Id).ToListAsync(cancellationToken);
    }

    public async Task<List<FactionEntity>> GetFactionsAsync(CancellationToken cancellationToken)
    {
        return await _db.Factions.AsNoTracking().OrderBy(row => row.SortOrder).ToListAsync(cancellationToken);
    }

    public async Task<Dictionary<string, string>> GetFactionNamesByIdAsync(CancellationToken cancellationToken)
    {
        return await _db.Factions.ToDictionaryAsync(row => row.Id, row => row.Name, cancellationToken);
    }

    public async Task<List<FactionAliasEntity>> GetFactionAliasesAsync(CancellationToken cancellationToken)
    {
        return await _db.FactionAliases.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<List<SystemAliasEntity>> GetSystemAliasesAsync(CancellationToken cancellationToken)
    {
        return await _db.SystemAliases.AsNoTracking().ToListAsync(cancellationToken);
    }
}
