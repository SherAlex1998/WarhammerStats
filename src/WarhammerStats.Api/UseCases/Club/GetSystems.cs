using WarhammerStats.Api.Controllers.Responses.Club;
using WarhammerStats.Api.Repositories;

namespace WarhammerStats.Api.UseCases.Club;

public sealed class GetSystems
{
    private readonly ReferenceDataRepository _referenceData;

    public GetSystems(ReferenceDataRepository referenceData)
    {
        _referenceData = referenceData;
    }

    public async Task<List<SystemResponse>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var systems = await _referenceData.GetSystemsAsync(cancellationToken);

        return systems
            .Select(system => new SystemResponse
            {
                Id = system.Id,
                Name = system.Name,
                HasTeams = system.HasTeams,
                HasPoints = system.HasPoints,
            })
            .ToList();
    }
}
