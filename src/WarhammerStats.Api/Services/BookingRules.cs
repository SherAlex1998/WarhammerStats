using WarhammerStats.Api.Repositories;

namespace WarhammerStats.Api.Services;

public sealed class BookingRules
{
    private const int BookingDays = 30;
    private const int MinPoints = 100;
    private const int MaxPoints = 10000;
    private const int MaxSideSize = 2;

    private readonly GameDayRepository _gameDays;
    private readonly ClubTableRepository _tables;
    private readonly ReferenceDataRepository _referenceData;

    public BookingRules(GameDayRepository gameDays, ClubTableRepository tables, ReferenceDataRepository referenceData)
    {
        _gameDays = gameDays;
        _tables = tables;
        _referenceData = referenceData;
    }

    public async Task<bool> IsDayOpenAsync(DateOnly date, CancellationToken cancellationToken)
    {
        var today = ClubCalendar.GetToday();
        if (date < today || date > today.AddDays(BookingDays)) return false;

        var gameDay = await _gameDays.FindAsync(date, cancellationToken);
        if (gameDay is null) return false;
        return gameDay.IsBookingOpen && !gameDay.IsCancelled;
    }

    public async Task<bool> IsTableOpenAsync(int tableNumber, CancellationToken cancellationToken)
    {
        var table = await _tables.FindAsync(tableNumber, cancellationToken);
        if (table is null) return false;
        return !table.IsHidden;
    }

    public async Task<bool> IsSystemCorrectAsync(
        string systemId, int? points, int hosts, int opponentsNeeded, CancellationToken cancellationToken)
    {
        var system = await _referenceData.FindSystemAsync(systemId, cancellationToken);
        if (system is null) return false;

        var isTeamGame = hosts > 1 || opponentsNeeded > 1;
        if (isTeamGame && !system.HasTeams) return false;
        if (points is not null && !system.HasPoints) return false;
        return true;
    }

    public static bool AreNumbersCorrect(int? points, int hosts, int opponentsNeeded, int opponents)
    {
        if (hosts < 1 || hosts > MaxSideSize) return false;
        if (opponentsNeeded < 1 || opponentsNeeded > MaxSideSize) return false;

        var isSeeking = opponents == 0;
        if (!isSeeking && opponents != opponentsNeeded) return false;

        if (points is null) return true;
        return points >= MinPoints && points <= MaxPoints;
    }

    public async Task<bool> AreFactionsCorrectAsync(
        string? systemId, List<string?> factionIds, CancellationToken cancellationToken)
    {
        var factions = await _referenceData.GetFactionsAsync(cancellationToken);
        foreach (var factionId in factionIds)
        {
            if (factionId is null) continue;

            var faction = factions.Find(row => row.Id == factionId);
            if (faction is null) return false;
            if (systemId is not null && faction.SystemId != systemId) return false;
        }
        return true;
    }
}
