using Microsoft.AspNetCore.Mvc.ModelBinding;
using WarhammerStats.Database.Messages;

namespace WarhammerStats.Api.Controllers.Requests.Messages;

public sealed record MessageListRequest : PaginationRequest
{
    [BindRequired]
    public required MessageStatus Status { get; init; }
}
