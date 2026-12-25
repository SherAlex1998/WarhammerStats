using Microsoft.AspNetCore.Mvc;
using WarhammerStats.Api.Controllers.Requests;
using WarhammerStats.Api.Controllers.Responses;
using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.UseCases;
using WarhammerStats.Database;

namespace WarhammerStats.Api.Controllers;

[ApiController]
[Route("api/messages")]
public sealed class MessagesController : ControllerBase
{
    private readonly ReceiveMessage _receiveMessage;
    private readonly GetMessageList _getMessageList;
    private readonly GetMessage _getMessage;
    private readonly ConfirmMessage _confirmMessage;
    private readonly RejectMessage _rejectMessage;
    private readonly RetryMessage _retryMessage;

    public MessagesController(
        ReceiveMessage receiveMessage,
        GetMessageList getMessageList,
        GetMessage getMessage,
        ConfirmMessage confirmMessage,
        RejectMessage rejectMessage,
        RetryMessage retryMessage)
    {
        _receiveMessage = receiveMessage;
        _getMessageList = getMessageList;
        _getMessage = getMessage;
        _confirmMessage = confirmMessage;
        _rejectMessage = rejectMessage;
        _retryMessage = retryMessage;
    }

    [HttpPost]
    public async Task<ActionResult<ReceiveMessageResponse>> Receive(
        [FromBody] ReceiveMessageRequest request, CancellationToken cancellationToken)
    {
        return await _receiveMessage.ExecuteAsync(request, cancellationToken);
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<MessageResponse>>> List(
        [FromQuery] MessageListRequest request, CancellationToken cancellationToken)
    {
        return await _getMessageList.ExecuteAsync(request, cancellationToken);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<MessageResponse>> Get([FromRoute] long id, CancellationToken cancellationToken)
    {
        var message = await _getMessage.ExecuteAsync(id, cancellationToken);
        if (message is null) return MessageNotFound(id);

        return message;
    }

    [HttpPost("{id:long}/confirm")]
    public async Task<ActionResult<ReviewMessageResponse>> Confirm([FromRoute] long id, CancellationToken cancellationToken)
    {
        var outcome = await _confirmMessage.ExecuteAsync(id, cancellationToken);
        return ToReviewResult(outcome, id, MessageStatus.Confirmed);
    }

    [HttpPost("{id:long}/reject")]
    public async Task<ActionResult<ReviewMessageResponse>> Reject([FromRoute] long id, CancellationToken cancellationToken)
    {
        var outcome = await _rejectMessage.ExecuteAsync(id, cancellationToken);
        return ToReviewResult(outcome, id, MessageStatus.Rejected);
    }

    [HttpPost("{id:long}/retry")]
    public async Task<ActionResult<ReviewMessageResponse>> Retry([FromRoute] long id, CancellationToken cancellationToken)
    {
        var outcome = await _retryMessage.ExecuteAsync(id, cancellationToken);
        return ToReviewResult(outcome, id, MessageStatus.Received);
    }

    private ActionResult<ReviewMessageResponse> ToReviewResult(ReviewOutcome outcome, long id, MessageStatus newStatus)
    {
        switch (outcome)
        {
            case ReviewOutcome.Done:
                return new ReviewMessageResponse { Id = id, Status = newStatus };
            case ReviewOutcome.MessageNotFound:
                return MessageNotFound(id);
            default:
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    detail: $"Message {id} is in a status that does not allow this action");
        }
    }

    private ObjectResult MessageNotFound(long id)
    {
        return Problem(statusCode: StatusCodes.Status404NotFound, detail: $"Message {id} not found");
    }
}
