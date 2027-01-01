using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;

namespace WarhammerStats.Api.UseCases.News;

public sealed class RemoveNewsImage
{
    private readonly NewsRepository _news;
    private readonly ILogger<RemoveNewsImage> _logger;

    public RemoveNewsImage(NewsRepository news, ILogger<RemoveNewsImage> logger)
    {
        _news = news;
        _logger = logger;
    }

    public async Task<SaveNewsOutcome> ExecuteAsync(long postId, CancellationToken cancellationToken)
    {
        var post = await _news.FindAsync(postId, cancellationToken);
        if (post is null) return SaveNewsOutcome.PostNotFound;

        await _news.ChangeImageAsync(postId, null, cancellationToken);
        ImageFolder.News.Delete(post.ImageFile);

        _logger.LogInformation("News post {Id}: image removed by admin", postId);
        return SaveNewsOutcome.Done;
    }
}
