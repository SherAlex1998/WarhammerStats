using WarhammerStats.Api.Controllers.Responses.Games;
using WarhammerStats.Api.Controllers.Responses.Messages;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Database.Messages;

namespace WarhammerStats.Api.Services;

public sealed class MessageResponseBuilder
{
    private readonly GameRepository _games;
    private readonly GameResponseBuilder _gameResponseBuilder;

    public MessageResponseBuilder(
        GameRepository games, GameResponseBuilder gameResponseBuilder)
    {
        _games = games;
        _gameResponseBuilder = gameResponseBuilder;
    }

    public async Task<List<MessageResponse>> BuildAsync(List<MessageEntity> messages, CancellationToken cancellationToken)
    {
        var messageIds = messages.Select(message => message.Id).ToList();
        var games = await _games.GetByMessageIdsAsync(messageIds, cancellationToken);
        var registrationsByGameId = await _gameResponseBuilder.BuildByGameIdAsync(games, cancellationToken);

        var responses = new List<MessageResponse>();
        foreach (var message in messages)
        {
            var messageGames = games.Where(game => game.MessageId == message.Id).ToList();
            var registrations = messageGames.Select(game => registrationsByGameId[game.Id]).ToList();
            var isCorrected = messageGames.Count > 0 && messageGames.All(game => game.IsCorrected);
            responses.Add(ToMessageResponse(message, registrations, isCorrected));
        }
        return responses;
    }

    private static MessageResponse ToMessageResponse(
        MessageEntity row, List<GameResponse> registrations, bool isCorrected)
    {
        return new MessageResponse
        {
            Id = row.Id,
            TelegramMessageId = row.TelegramMessageId,
            AuthorTelegramId = row.AuthorTelegramId,
            AuthorName = row.AuthorName,
            AuthorUsername = row.AuthorUsername,
            SentAt = row.SentAt,
            Text = row.Text,
            Status = row.Status,
            Problems = row.Problems,
            Error = row.Error,
            IsCorrected = isCorrected,
            Registrations = registrations,
        };
    }
}
