using Microsoft.EntityFrameworkCore;
using WarhammerStats.MessageProcessor.Models;
using WarhammerStats.Database;

namespace WarhammerStats.MessageProcessor.Infrastructure.Database;

public sealed class PostgresReferenceDataStore : IReferenceDataStore
{
    private readonly DbContextOptions<StatsDbContext> _options;

    public PostgresReferenceDataStore(DbContextOptions<StatsDbContext> options)
    {
        _options = options;
    }

    public async Task<ReferenceData> LoadAsync(CancellationToken cancellationToken)
    {
        await using var db = new StatsDbContext(_options);

        var factions = await db.Factions.AsNoTracking().OrderBy(row => row.SortOrder).ToListAsync(cancellationToken);
        var factionAliases = await db.FactionAliases.AsNoTracking().OrderBy(row => row.Id).ToListAsync(cancellationToken);
        var systems = await db.GameSystems.AsNoTracking().OrderBy(row => row.SortOrder).ToListAsync(cancellationToken);
        var systemAliases = await db.SystemAliases.AsNoTracking().OrderBy(row => row.Id).ToListAsync(cancellationToken);
        var weekdays = await db.GameWeekdays.AsNoTracking().OrderBy(row => row.SortOrder).ToListAsync(cancellationToken);
        var weekdayAliases = await db.WeekdayAliases.AsNoTracking().OrderBy(row => row.Id).ToListAsync(cancellationToken);

        return new ReferenceData
        {
            Factions = factions.Select(row => ToFaction(row, factionAliases)).ToList(),
            Systems = systems.Select(row => ToGameSystem(row, systemAliases)).ToList(),
            Weekdays = weekdays.Select(row => ToGameWeekday(row, weekdayAliases)).ToList(),
        };
    }

    private static Faction ToFaction(FactionEntity row, List<FactionAliasEntity> aliases)
    {
        return new Faction
        {
            Id = row.Id,
            SystemId = row.SystemId,
            Name = row.Name,
            Group = row.Group,
            Parent = row.ParentId,
            Aliases = aliases.Where(alias => alias.FactionId == row.Id).Select(alias => alias.Alias).ToList(),
        };
    }

    private static GameSystem ToGameSystem(GameSystemEntity row, List<SystemAliasEntity> aliases)
    {
        return new GameSystem
        {
            Id = row.Id,
            Name = row.Name,
            Aliases = aliases.Where(alias => alias.SystemId == row.Id).Select(alias => alias.Alias).ToList(),
        };
    }

    private static GameWeekday ToGameWeekday(GameWeekdayEntity row, List<WeekdayAliasEntity> aliases)
    {
        return new GameWeekday
        {
            Id = row.Id,
            Name = row.Name,
            Aliases = aliases.Where(alias => alias.WeekdayId == row.Id).Select(alias => alias.Alias).ToList(),
        };
    }
}
