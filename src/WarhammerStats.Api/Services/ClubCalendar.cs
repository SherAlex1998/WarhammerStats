namespace WarhammerStats.Api.Services;

public static class ClubCalendar
{
    private static readonly TimeSpan TashkentOffset = TimeSpan.FromHours(5);

    public static DateOnly GetToday()
    {
        return DateOnly.FromDateTime(DateTime.UtcNow + TashkentOffset);
    }

    public static DateOnly FindEndOfNextMonth(DateOnly date)
    {
        var startOfMonth = new DateOnly(date.Year, date.Month, 1);
        return startOfMonth.AddMonths(2).AddDays(-1);
    }

    public static List<DateOnly> FindDates(DateOnly from, DateOnly to, List<DayOfWeek> weekdays)
    {
        var dates = new List<DateOnly>();
        for (var date = from; date <= to; date = date.AddDays(1))
        {
            if (weekdays.Contains(date.DayOfWeek)) dates.Add(date);
        }
        return dates;
    }
}
