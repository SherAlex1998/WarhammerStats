using System.ComponentModel.DataAnnotations;

namespace WarhammerStats.Api.Controllers.Requests.Accounts;

public sealed record AccountListRequest : PaginationRequest
{
    [MaxLength(100)]
    public string? Query { get; init; }
}
