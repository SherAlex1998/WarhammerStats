using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;

namespace WarhammerStats.Api.UseCases.Club;

public sealed class HideTable
{
    private readonly ClubTableRepository _tables;
    private readonly ILogger<HideTable> _logger;

    public HideTable(ClubTableRepository tables, ILogger<HideTable> logger)
    {
        _tables = tables;
        _logger = logger;
    }

    public async Task<SaveTableOutcome> ExecuteAsync(int number, bool isHidden, CancellationToken cancellationToken)
    {
        var isChanged = await _tables.TryHideAsync(number, isHidden, cancellationToken);
        if (!isChanged) return SaveTableOutcome.TableNotFound;

        _logger.LogInformation("Table {Number}: changed by admin, hidden: {IsHidden}", number, isHidden);
        return SaveTableOutcome.Done;
    }
}
