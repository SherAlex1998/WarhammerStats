using WarhammerStats.Api.Models.Enums;

namespace WarhammerStats.Api.Controllers.Responses.Club;

public sealed record FactionResponse
{
    public required string Id { get; init; }
    public required string SystemId { get; init; }
    public required string Name { get; init; }

    public required FactionGroup Group { get; init; }
}
