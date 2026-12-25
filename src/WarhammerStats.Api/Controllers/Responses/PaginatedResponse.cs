namespace WarhammerStats.Api.Controllers.Responses;

public sealed record PaginatedResponse<TItem>
{
    public required List<TItem> Items { get; init; }

    public required int Page { get; init; }
    public required int PageSize { get; init; }

    public required int TotalCount { get; init; }
    public required int TotalPages { get; init; }
}
