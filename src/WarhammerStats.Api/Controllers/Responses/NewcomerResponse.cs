namespace WarhammerStats.Api.Controllers.Responses;

public sealed record NewcomerResponse
{
    public required string Name { get; init; }
    public required SignInResponse SignIn { get; init; }
}
