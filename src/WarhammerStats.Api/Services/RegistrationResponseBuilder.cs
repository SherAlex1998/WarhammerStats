using WarhammerStats.Api.Controllers.Responses;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Database;

namespace WarhammerStats.Api.Services;

public sealed class RegistrationResponseBuilder
{
    private readonly RegistrationRepository _registrations;
    private readonly ReferenceDataRepository _referenceData;

    public RegistrationResponseBuilder(RegistrationRepository registrations, ReferenceDataRepository referenceData)
    {
        _registrations = registrations;
        _referenceData = referenceData;
    }

    public async Task<List<RegistrationResponse>> BuildAsync(
        List<RegistrationEntity> registrations, CancellationToken cancellationToken)
    {
        var registrationIds = registrations.Select(registration => registration.Id).ToList();
        var players = await _registrations.GetPlayersAsync(registrationIds, cancellationToken);

        var systemNames = await _referenceData.GetSystemNamesByIdAsync(cancellationToken);
        var factionNames = await _referenceData.GetFactionNamesByIdAsync(cancellationToken);

        var playersByRegistration = players.ToLookup(
            player => player.RegistrationId,
            player => ToPlayerResponse(player, factionNames));

        return registrations
            .Select(registration => ToRegistrationResponse(registration, systemNames, playersByRegistration))
            .ToList();
    }

    private static RegistrationResponse ToRegistrationResponse(
        RegistrationEntity row,
        Dictionary<string, string> systemNames,
        ILookup<long, PlayerResponse> playersByRegistration)
    {
        return new RegistrationResponse
        {
            GameDate = row.GameDate,
            TableNumber = row.TableNumber,
            SystemId = row.SystemId,
            SystemName = FindName(systemNames, row.SystemId),
            Points = row.Points,
            OpponentsNeeded = row.OpponentsNeeded,
            Players = playersByRegistration[row.Id].ToList(),
        };
    }

    private static PlayerResponse ToPlayerResponse(RegistrationPlayerEntity row, Dictionary<string, string> factionNames)
    {
        return new PlayerResponse
        {
            Name = row.Name,
            Side = row.Side,
            FactionId = row.FactionId,
            FactionName = FindName(factionNames, row.FactionId),
            FactionQuote = row.FactionQuote,
        };
    }

    private static string? FindName(Dictionary<string, string> names, string? id)
    {
        if (id is null) return null;
        return names.GetValueOrDefault(id);
    }
}
