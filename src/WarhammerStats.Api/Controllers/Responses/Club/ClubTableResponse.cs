namespace WarhammerStats.Api.Controllers.Responses.Club;

public sealed record ClubTableResponse
{
    public required int Number { get; init; }
    public required string? ImageUrl { get; init; }
    public required bool IsHidden { get; init; }
}
