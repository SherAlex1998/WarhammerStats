using WarhammerStats.Api.Controllers.Responses;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;
using WarhammerStats.Database;

namespace WarhammerStats.Api.UseCases;

public sealed class GetUpcomingRegistrations
{
    private const string AuthorAsPlayer = "я";

    private static readonly TimeSpan TashkentOffset = TimeSpan.FromHours(5);

    private readonly RegistrationRepository _registrations;
    private readonly MessageRepository _messages;
    private readonly RegistrationResponseBuilder _responseBuilder;

    public GetUpcomingRegistrations(
        RegistrationRepository registrations, MessageRepository messages, RegistrationResponseBuilder responseBuilder)
    {
        _registrations = registrations;
        _messages = messages;
        _responseBuilder = responseBuilder;
    }

    public async Task<UpcomingRegistrationsResponse> ExecuteAsync(CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow + TashkentOffset);
        var accepted = await _registrations.GetAcceptedFromDateAsync(today, cancellationToken);
        var needsReview = await _registrations.GetNeedsReviewFromDateAsync(today, cancellationToken);

        return new UpcomingRegistrationsResponse
        {
            FromDate = today,
            Accepted = await ToResponsesAsync(accepted, cancellationToken),
            NeedsReview = await ToResponsesAsync(needsReview, cancellationToken),
        };
    }

    private async Task<List<RegistrationResponse>> ToResponsesAsync(
        List<RegistrationEntity> registrations, CancellationToken cancellationToken)
    {
        var responses = await _responseBuilder.BuildAsync(registrations, cancellationToken);

        var messageIds = registrations.Select(registration => registration.MessageId).Distinct().ToList();
        var authorNames = await _messages.GetAuthorNamesByIdAsync(messageIds, cancellationToken);

        return registrations
            .Zip(responses, (registration, response) =>
                NameAuthor(response, authorNames.GetValueOrDefault(registration.MessageId)))
            .ToList();
    }

    private static RegistrationResponse NameAuthor(RegistrationResponse registration, string? authorName)
    {
        if (authorName is null) return registration;

        var players = new List<PlayerResponse>();
        foreach (var player in registration.Players)
        {
            var isAuthor = string.Equals(player.Name, AuthorAsPlayer, StringComparison.OrdinalIgnoreCase);
            players.Add(isAuthor ? player with { Name = authorName } : player);
        }
        return registration with { Players = players };
    }
}
