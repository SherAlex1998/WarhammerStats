using System.ComponentModel.DataAnnotations;

namespace WarhammerStats.Api.Controllers.Requests;

public record PaginationRequest
{
    [Range(1, 100_000)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 20;
}
