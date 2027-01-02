using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;

namespace WarhammerStats.Api.UseCases.Club;

public sealed class AddTable
{
    private readonly ClubTableRepository _tables;
    private readonly ILogger<AddTable> _logger;

    public AddTable(ClubTableRepository tables, ILogger<AddTable> logger)
    {
        _tables = tables;
        _logger = logger;
    }

    public async Task<SaveTableOutcome> ExecuteAsync(int number, CancellationToken cancellationToken)
    {
        var isAdded = await _tables.TryAddAsync(number, cancellationToken);
        if (!isAdded) return SaveTableOutcome.TableExists;

        _logger.LogInformation("Table {Number}: added by admin", number);
        return SaveTableOutcome.Done;
    }
}
