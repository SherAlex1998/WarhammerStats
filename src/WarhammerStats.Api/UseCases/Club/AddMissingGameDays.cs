using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;

namespace WarhammerStats.Api.UseCases.Club;

public sealed class AddMissingGameDays
{
    private readonly GameDayRepository _gameDays;
    private readonly ReferenceDataRepository _referenceData;
    private readonly ILogger<AddMissingGameDays> _logger;

    public AddMissingGameDays(
        GameDayRepository gameDays, ReferenceDataRepository referenceData, ILogger<AddMissingGameDays> logger)
    {
        _gameDays = gameDays;
        _referenceData = referenceData;
        _logger = logger;
    }

    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var weekdayIds = await _referenceData.GetGameWeekdayIdsAsync(cancellationToken);
        var weekdays = weekdayIds.Select(weekdayId => Enum.Parse<DayOfWeek>(weekdayId)).ToList();

        var today = ClubCalendar.GetToday();
        var lastDate = ClubCalendar.FindEndOfNextMonth(today);
        var dates = ClubCalendar.FindDates(today, lastDate, weekdays);

        var addedCount = await _gameDays.AddMissingAsync(dates, cancellationToken);
        if (addedCount > 0) _logger.LogInformation("Game days added: {Count}, up to {LastDate:yyyy-MM-dd}", addedCount, lastDate);
    }
}
