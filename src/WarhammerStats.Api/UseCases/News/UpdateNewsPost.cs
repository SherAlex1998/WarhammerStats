using WarhammerStats.Api.Controllers.Requests.News;
using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;

namespace WarhammerStats.Api.UseCases.News;

public sealed class UpdateNewsPost
{
    private readonly NewsRepository _news;
    private readonly ILogger<UpdateNewsPost> _logger;

    public UpdateNewsPost(NewsRepository news, ILogger<UpdateNewsPost> logger)
    {
        _news = news;
        _logger = logger;
    }

    public async Task<SaveNewsOutcome> ExecuteAsync(
        long postId, NewsPostRequest request, CancellationToken cancellationToken)
    {
        var isUpdated = await _news.TryUpdateAsync(postId, request.Title, request.Text, cancellationToken);
        if (!isUpdated) return SaveNewsOutcome.PostNotFound;

        _logger.LogInformation("News post {Id}: changed by admin", postId);
        return SaveNewsOutcome.Done;
    }
}
