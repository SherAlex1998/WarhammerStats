using WarhammerStats.Api.Controllers.Responses;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Database;

namespace WarhammerStats.Api.Services;

public sealed class MessageResponseBuilder
{
    private readonly RegistrationRepository _registrations;
    private readonly RegistrationResponseBuilder _registrationResponseBuilder;

    public MessageResponseBuilder(
        RegistrationRepository registrations, RegistrationResponseBuilder registrationResponseBuilder)
    {
        _registrations = registrations;
        _registrationResponseBuilder = registrationResponseBuilder;
    }

    public async Task<List<MessageResponse>> BuildAsync(List<MessageEntity> messages, CancellationToken cancellationToken)
    {
        var messageIds = messages.Select(message => message.Id).ToList();
        var registrations = await _registrations.GetByMessageIdsAsync(messageIds, cancellationToken);
        var responses = await _registrationResponseBuilder.BuildAsync(registrations, cancellationToken);

        var registrationsByMessage = registrations
            .Zip(responses)
            .ToLookup(pair => pair.First.MessageId, pair => pair.Second);

        return messages
            .Select(message => ToMessageResponse(message, registrationsByMessage))
            .ToList();
    }

    private static MessageResponse ToMessageResponse(
        MessageEntity row, ILookup<long, RegistrationResponse> registrationsByMessage)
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
            Registrations = registrationsByMessage[row.Id].ToList(),
        };
    }
}
