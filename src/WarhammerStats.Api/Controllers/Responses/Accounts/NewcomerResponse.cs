namespace WarhammerStats.Api.Controllers.Responses.Accounts;

public sealed record NewcomerResponse
{
    public required string Name { get; init; }
    public required SignInResponse SignIn { get; init; }
}
