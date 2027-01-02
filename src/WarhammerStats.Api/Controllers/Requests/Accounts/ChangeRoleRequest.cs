using WarhammerStats.Database.Accounts;

namespace WarhammerStats.Api.Controllers.Requests.Accounts;

public sealed record ChangeRoleRequest
{
    public required AccountRole Role { get; init; }
}
