namespace WarhammerStats.Api.Controllers.Responses;

public sealed record UpcomingRegistrationsResponse
{
    public required DateOnly FromDate { get; init; }
    public required List<RegistrationResponse> Accepted { get; init; }
    public required List<RegistrationResponse> NeedsReview { get; init; }
}
