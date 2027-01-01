using Microsoft.AspNetCore.Mvc.ModelBinding;
using WarhammerStats.Database.Messages;

namespace WarhammerStats.Api.Controllers.Requests;

public sealed record MessageListRequest : PaginationRequest
{
    [BindRequired]
    public required MessageStatus Status { get; init; }
}
