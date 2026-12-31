using Microsoft.EntityFrameworkCore;
using WarhammerStats.Database;

namespace WarhammerStats.Api.Repositories;

public sealed class GameDayRepository
{
    private readonly StatsDbContext _db;

    public GameDayRepository(StatsDbContext db)
    {
        _db = db;
    }

    public async Task<List<GameDayEntity>> GetActiveFromDateAsync(DateOnly fromDate, CancellationToken cancellationToken)
    {
        return await _db.GameDays
            .AsNoTracking()
            .Where(row => row.Date >= fromDate && !row.IsCancelled)
            .OrderBy(row => row.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> AddMissingAsync(List<DateOnly> dates, CancellationToken cancellationToken)
    {
        var existingDates = await _db.GameDays
            .Where(row => dates.Contains(row.Date))
            .Select(row => row.Date)
            .ToListAsync(cancellationToken);

        var missingDates = dates.Except(existingDates).ToList();
        _db.GameDays.AddRange(missingDates.Select(date => new GameDayEntity { Date = date }));
        await _db.SaveChangesAsync(cancellationToken);

        return missingDates.Count;
    }
}
