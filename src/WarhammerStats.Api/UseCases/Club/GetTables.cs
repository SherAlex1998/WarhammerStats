using WarhammerStats.Api.Controllers.Responses.Club;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;

namespace WarhammerStats.Api.UseCases.Club;

public sealed class GetTables
{
    private readonly ClubTableRepository _tables;

    public GetTables(ClubTableRepository tables)
    {
        _tables = tables;
    }

    public async Task<List<ClubTableResponse>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var tables = await _tables.GetAllAsync(cancellationToken);

        return tables
            .Select(table => new ClubTableResponse
            {
                Number = table.Number,
                ImageUrl = ImageFolder.Tables.FindUrl(table.ImageFile),
                IsHidden = table.IsHidden,
            })
            .ToList();
    }
}
