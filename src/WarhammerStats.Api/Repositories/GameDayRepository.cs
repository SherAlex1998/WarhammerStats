using Microsoft.EntityFrameworkCore;
using WarhammerStats.Database;
using WarhammerStats.Database.Club;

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

    public async Task<List<GameDayEntity>> GetFromDateAsync(DateOnly fromDate, CancellationToken cancellationToken)
    {
        return await _db.GameDays
            .AsNoTracking()
            .Where(row => row.Date >= fromDate)
            .OrderBy(row => row.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> TryAddAsync(DateOnly date, CancellationToken cancellationToken)
    {
        try
        {
            _db.GameDays.Add(new GameDayEntity { Date = date });
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException e) when (DatabaseErrors.IsDuplicate(e))
        {
            _db.ChangeTracker.Clear();
            return false;
        }
    }

    public async Task<bool> TryUpdateAsync(GameDayEntity gameDay, CancellationToken cancellationToken)
    {
        var changedRows = await _db.GameDays
            .Where(row => row.Date == gameDay.Date)
            .ExecuteUpdateAsync(update => update
                .SetProperty(row => row.IsCancelled, gameDay.IsCancelled)
                .SetProperty(row => row.Comment, gameDay.Comment)
                .SetProperty(row => row.Title, gameDay.Title)
                .SetProperty(row => row.Description, gameDay.Description)
                .SetProperty(row => row.IsBookingOpen, gameDay.IsBookingOpen), cancellationToken);

        return changedRows > 0;
    }

    public async Task<GameDayEntity?> FindAsync(DateOnly date, CancellationToken cancellationToken)
    {
        return await _db.GameDays.AsNoTracking().SingleOrDefaultAsync(row => row.Date == date, cancellationToken);
    }

    public async Task<List<GameDayEntity>> GetCancelledFromDateAsync(DateOnly fromDate, CancellationToken cancellationToken)
    {
        return await _db.GameDays
            .AsNoTracking()
            .Where(row => row.Date >= fromDate && row.IsCancelled)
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
