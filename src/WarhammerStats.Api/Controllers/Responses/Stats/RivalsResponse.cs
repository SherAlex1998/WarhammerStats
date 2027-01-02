namespace WarhammerStats.Api.Controllers.Responses.Stats;

public sealed record RivalsResponse
{
    public required PlayerNameResponse First { get; init; }
    public required PlayerNameResponse Second { get; init; }
    public required int GameCount { get; init; }
}
