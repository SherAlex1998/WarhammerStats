using WarhammerStats.Database;

namespace WarhammerStats.Api.Controllers.Responses;

public sealed record ReviewMessageResponse
{
    public required long Id { get; init; }
    public required MessageStatus Status { get; init; }
}
