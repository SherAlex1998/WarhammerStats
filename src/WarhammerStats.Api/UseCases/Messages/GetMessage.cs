using WarhammerStats.Api.Controllers.Responses.Messages;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;

namespace WarhammerStats.Api.UseCases.Messages;

public sealed class GetMessage
{
    private readonly MessageRepository _messages;
    private readonly MessageResponseBuilder _responseBuilder;

    public GetMessage(MessageRepository messages, MessageResponseBuilder responseBuilder)
    {
        _messages = messages;
        _responseBuilder = responseBuilder;
    }

    public async Task<MessageResponse?> ExecuteAsync(long messageId, CancellationToken cancellationToken)
    {
        var message = await _messages.FindAsync(messageId, cancellationToken);
        if (message is null) return null;

        var responses = await _responseBuilder.BuildAsync([message], cancellationToken);
        return responses.Single();
    }
}
