namespace WarhammerStats.Api.Controllers.Requests.Club;

public sealed record UpdateTableRequest
{
    public required bool IsHidden { get; init; }
}
