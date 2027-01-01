using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;

namespace WarhammerStats.Api.UseCases.Club;

public sealed class ChangeTableImage
{
    private readonly ClubTableRepository _tables;
    private readonly ILogger<ChangeTableImage> _logger;

    public ChangeTableImage(ClubTableRepository tables, ILogger<ChangeTableImage> logger)
    {
        _tables = tables;
        _logger = logger;
    }

    public async Task<SaveTableOutcome> ExecuteAsync(
        int number, Stream picture, string contentType, CancellationToken cancellationToken)
    {
        var table = await _tables.FindAsync(number, cancellationToken);
        if (table is null) return SaveTableOutcome.TableNotFound;

        var imageFile = await TableImages.TrySaveAsync(number, picture, contentType, cancellationToken);
        if (imageFile is null) return SaveTableOutcome.ImageIsWrong;

        await _tables.ChangeImageAsync(number, imageFile, cancellationToken);
        if (table.ImageFile is not null) TableImages.Delete(table.ImageFile);

        _logger.LogInformation("Table {Number}: image changed by admin", number);
        return SaveTableOutcome.Done;
    }
}
