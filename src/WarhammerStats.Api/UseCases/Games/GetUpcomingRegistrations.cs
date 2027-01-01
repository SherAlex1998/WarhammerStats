using WarhammerStats.Api.Controllers.Responses.Games;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;
using WarhammerStats.Database.Games;

namespace WarhammerStats.Api.UseCases.Games;

public sealed class GetUpcomingRegistrations
{
    private readonly GameRepository _games;
    private readonly MessageRepository _messages;
    private readonly GameResponseBuilder _responseBuilder;

    public GetUpcomingRegistrations(
        GameRepository games, MessageRepository messages, GameResponseBuilder responseBuilder)
    {
        _games = games;
        _messages = messages;
        _responseBuilder = responseBuilder;
    }

    public async Task<UpcomingRegistrationsResponse> ExecuteAsync(CancellationToken cancellationToken)
    {
        var today = ClubCalendar.GetToday();
        var accepted = await _games.GetFromDateAsync(today, GameStatus.Active, cancellationToken);
        var needsReview = await _games.GetFromDateAsync(today, GameStatus.NeedsReview, cancellationToken);

        return new UpcomingRegistrationsResponse
        {
            Accepted = await _responseBuilder.BuildAsync(accepted, cancellationToken),
            NeedsReview = await BuildForReviewAsync(needsReview, cancellationToken),
        };
    }

    private async Task<List<GameResponse>> BuildForReviewAsync(
        List<GameEntity> games, CancellationToken cancellationToken)
    {
        var registrationsByGameId = await _responseBuilder.BuildByGameIdAsync(games, cancellationToken);
        var authorNamesByMessageId = await _messages.GetAuthorNamesByIdAsync(GetMessageIds(games), cancellationToken);

        var registrations = new List<GameResponse>();
        foreach (var game in games)
        {
            var registration = registrationsByGameId[game.Id];
            if (game.MessageId is not null)
            {
                var authorName = authorNamesByMessageId[game.MessageId.Value];
                registration = NameAuthor(registration, authorName);
            }
            registrations.Add(registration);
        }
        return registrations;
    }

    private static List<long> GetMessageIds(List<GameEntity> games)
    {
        var messageIds = new List<long>();
        foreach (var game in games)
        {
            if (game.MessageId is not null) messageIds.Add(game.MessageId.Value);
        }
        return messageIds;
    }

    private static GameResponse NameAuthor(GameResponse registration, string? authorName)
    {
        if (authorName is null) return registration;

        var players = new List<PlayerResponse>();
        foreach (var player in registration.Players)
        {
            var isAuthor = GameBooking.IsAuthor(player.Name);
            players.Add(isAuthor ? player with { Name = authorName } : player);
        }
        return registration with { Players = players };
    }
}
