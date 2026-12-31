using WarhammerStats.Database;

namespace WarhammerStats.Api.Controllers.Requests;

public sealed record ChangeRoleRequest
{
    public required AccountRole Role { get; init; }
}
