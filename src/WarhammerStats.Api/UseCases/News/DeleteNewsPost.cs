using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;

namespace WarhammerStats.Api.UseCases.News;

public sealed class DeleteNewsPost
{
    private readonly NewsRepository _news;
    private readonly ILogger<DeleteNewsPost> _logger;

    public DeleteNewsPost(NewsRepository news, ILogger<DeleteNewsPost> logger)
    {
        _news = news;
        _logger = logger;
    }

    public async Task<SaveNewsOutcome> ExecuteAsync(long postId, CancellationToken cancellationToken)
    {
        var post = await _news.FindAsync(postId, cancellationToken);
        if (post is null) return SaveNewsOutcome.PostNotFound;

        await _news.DeleteAsync(postId, cancellationToken);
        ImageFolder.News.Delete(post.ImageFile);

        _logger.LogInformation("News post {Id}: deleted by admin", postId);
        return SaveNewsOutcome.Done;
    }
}
