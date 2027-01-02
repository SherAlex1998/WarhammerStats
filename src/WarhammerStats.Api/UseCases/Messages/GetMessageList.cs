using WarhammerStats.Api.Controllers.Requests.Messages;
using WarhammerStats.Api.Controllers.Responses;
using WarhammerStats.Api.Controllers.Responses.Messages;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;

namespace WarhammerStats.Api.UseCases.Messages;

public sealed class GetMessageList
{
    private readonly MessageRepository _messages;
    private readonly MessageResponseBuilder _responseBuilder;

    public GetMessageList(MessageRepository messages, MessageResponseBuilder responseBuilder)
    {
        _messages = messages;
        _responseBuilder = responseBuilder;
    }

    public async Task<PaginatedResponse<MessageResponse>> ExecuteAsync(MessageListRequest request, CancellationToken cancellationToken)
    {
        var totalCount = await _messages.CountByStatusAsync(request.Status, cancellationToken);
        var messages = await _messages.GetPageByStatusAsync(request.Status, request.Page, request.PageSize, cancellationToken);

        return new PaginatedResponse<MessageResponse>
        {
            Items = await _responseBuilder.BuildAsync(messages, cancellationToken),
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            TotalPages = (totalCount + request.PageSize - 1) / request.PageSize,
        };
    }
}
