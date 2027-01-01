using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Database.Accounts;

namespace WarhammerStats.Api.Controllers.Responses;

public sealed record AccountResponse
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public required bool ShowsNickname { get; init; }
    public required AccountRole Role { get; init; }
    public required List<Permission> Permissions { get; init; }
    public required List<SignInResponse> SignIns { get; init; }
}

public sealed record SignInResponse
{
    public required string Method { get; init; }
    public required string? Nickname { get; init; }
}
