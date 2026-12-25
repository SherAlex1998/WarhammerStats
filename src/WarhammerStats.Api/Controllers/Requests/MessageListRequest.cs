using Microsoft.AspNetCore.Mvc.ModelBinding;
using WarhammerStats.Database;

namespace WarhammerStats.Api.Controllers.Requests;

public sealed record MessageListRequest : PaginationRequest
{
    [BindRequired]
    public required MessageStatus Status { get; init; }
}
