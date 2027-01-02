namespace WarhammerStats.Api.Controllers.Responses.Stats;

public sealed record StatsSummaryResponse
{
    public required int GameCount { get; init; }
    public required int PlayerCount { get; init; }
    public required int ParticipantCount { get; init; }

    public required List<FactionCountResponse> Factions { get; init; }
    public required List<MatchupResponse> Matchups { get; init; }
    public required List<GameDayCountResponse> GameDays { get; init; }

    public required List<ActivePlayerResponse> ActivePlayers { get; init; }
    public required List<RivalsResponse> Rivals { get; init; }
}
