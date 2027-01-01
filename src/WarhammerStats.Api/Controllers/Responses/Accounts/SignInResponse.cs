namespace WarhammerStats.Api.Controllers.Responses.Accounts;

public sealed record SignInResponse
{
    public required string Method { get; init; }
    public required string? Nickname { get; init; }
}
