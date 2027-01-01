using WarhammerStats.Api.Models.Enums;

namespace WarhammerStats.Api.Controllers.Responses.Messages;

public sealed record ReceiveMessageResponse
{
    public required long Id { get; init; }

    public required ReceiveOutcome Outcome { get; init; }
}
