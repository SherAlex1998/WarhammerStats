using Microsoft.EntityFrameworkCore;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;
using WarhammerStats.Database.Club;

namespace WarhammerStats.Api.Tests;

public sealed class BookingSlots
{
    private const int TableCount = 8;

    private static int _lastSlot = -1;

    private readonly ApiFixture _api;

    public BookingSlots(ApiFixture api)
    {
        _api = api;
    }

    public async Task<(DateOnly Date, int Table)> PickAsync()
    {
        var slot = Interlocked.Increment(ref _lastSlot);
        var date = ClubCalendar.GetToday().AddDays(1 + slot / TableCount);
        await SaveDayAsync(new GameDayEntity { Date = date });
        return (date, slot % TableCount + 1);
    }

    public async Task SaveDayAsync(GameDayEntity day)
    {
        await using var db = _api.CreateDatabase();
        var isKnown = await db.GameDays.AnyAsync(row => row.Date == day.Date);
        if (isKnown) db.GameDays.Update(day);
        else db.GameDays.Add(day);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException e) when (DatabaseErrors.IsDuplicate(e))
        {
        }
    }
}
