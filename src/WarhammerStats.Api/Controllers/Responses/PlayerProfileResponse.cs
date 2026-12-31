namespace WarhammerStats.Api.Controllers.Responses;

public sealed record PlayerProfileResponse
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public required List<SignInResponse> SignIns { get; init; }
}
