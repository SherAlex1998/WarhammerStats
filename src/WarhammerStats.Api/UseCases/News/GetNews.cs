using WarhammerStats.Api.Controllers.Requests;
using WarhammerStats.Api.Controllers.Responses;
using WarhammerStats.Api.Controllers.Responses.News;
using WarhammerStats.Api.Repositories;

namespace WarhammerStats.Api.UseCases.News;

public sealed class GetNews
{
    private readonly NewsRepository _news;

    public GetNews(NewsRepository news)
    {
        _news = news;
    }

    public async Task<PaginatedResponse<NewsPostResponse>> ExecuteAsync(
        PaginationRequest request, CancellationToken cancellationToken)
    {
        var totalCount = await _news.CountAsync(cancellationToken);
        var totalPages = (totalCount + request.PageSize - 1) / request.PageSize;
        var page = Math.Clamp(request.Page, 1, Math.Max(totalPages, 1));
        var posts = await _news.GetPageAsync(page, request.PageSize, cancellationToken);

        return new PaginatedResponse<NewsPostResponse>
        {
            Items = posts.Select(post => NewsPostResponse.FromEntity(post)).ToList(),
            Page = page,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
        };
    }
}
