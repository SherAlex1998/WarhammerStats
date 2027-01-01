namespace WarhammerStats.Api.Controllers.Requests;

public sealed record UpdateTableRequest
{
    public required bool IsHidden { get; init; }
}
