using WarhammerStats.Database.Messages;

namespace WarhammerStats.Api.Controllers.Responses.Messages;

public sealed record ReviewMessageResponse
{
    public required long Id { get; init; }
    public required MessageStatus Status { get; init; }
}
