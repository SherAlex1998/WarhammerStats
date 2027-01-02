using WarhammerStats.Api.Controllers.Responses.Club;
using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;

namespace WarhammerStats.Api.UseCases.Club;

public sealed class GetFactions
{
    private readonly ReferenceDataRepository _referenceData;

    public GetFactions(ReferenceDataRepository referenceData)
    {
        _referenceData = referenceData;
    }

    public async Task<List<FactionResponse>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var factions = await _referenceData.GetFactionsAsync(cancellationToken);

        return factions
            .Select(faction => new FactionResponse
            {
                Id = faction.Id,
                SystemId = faction.SystemId,
                Name = faction.Name,
                Group = Enum.Parse<FactionGroup>(faction.Group),
            })
            .ToList();
    }
}
