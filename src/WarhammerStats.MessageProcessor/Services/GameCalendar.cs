namespace WarhammerStats.MessageProcessor.Services;

public static class GameCalendar
{
    private static readonly TimeSpan TashkentOffset = TimeSpan.FromHours(5);
    private static readonly TimeSpan GameDayEnd = TimeSpan.FromHours(19);

    public static DateOnly FindGameDate(DateTime sentAtUtc, IReadOnlyList<DayOfWeek> writtenWeekdays)
    {
        if (writtenWeekdays.Count == 0) return FindDefaultDate(sentAtUtc);

        var dates = writtenWeekdays.Select(weekday => FindNearest(sentAtUtc, weekday));
        return dates.Min();
    }

    private static DateOnly FindDefaultDate(DateTime sentAtUtc)
    {
        var localTime = sentAtUtc + TashkentOffset;

        var isSundayBeforeGamesEnd = localTime.DayOfWeek == DayOfWeek.Sunday && localTime.TimeOfDay < GameDayEnd;
        if (isSundayBeforeGamesEnd) return DateOnly.FromDateTime(localTime);

        return FindNearest(sentAtUtc, DayOfWeek.Saturday);
    }

    private static DateOnly FindNearest(DateTime sentAtUtc, DayOfWeek weekday)
    {
        var localTime = sentAtUtc + TashkentOffset;

        var daysAhead = ((int)weekday - (int)localTime.DayOfWeek + 7) % 7;
        if (daysAhead == 0 && localTime.TimeOfDay >= GameDayEnd) daysAhead = 7;

        return DateOnly.FromDateTime(localTime).AddDays(daysAhead);
    }
}
