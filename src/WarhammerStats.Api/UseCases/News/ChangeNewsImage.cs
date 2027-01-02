using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;

namespace WarhammerStats.Api.UseCases.News;

public sealed class ChangeNewsImage
{
    private readonly NewsRepository _news;
    private readonly ILogger<ChangeNewsImage> _logger;

    public ChangeNewsImage(NewsRepository news, ILogger<ChangeNewsImage> logger)
    {
        _news = news;
        _logger = logger;
    }

    public async Task<SaveNewsOutcome> ExecuteAsync(
        long postId, Stream picture, string contentType, CancellationToken cancellationToken)
    {
        var post = await _news.FindAsync(postId, cancellationToken);
        if (post is null) return SaveNewsOutcome.PostNotFound;

        var imageFile = await ImageFolder.News.TrySaveAsync(postId, picture, contentType, cancellationToken);
        if (imageFile is null) return SaveNewsOutcome.ImageIsWrong;

        await _news.ChangeImageAsync(postId, imageFile, cancellationToken);
        ImageFolder.News.Delete(post.ImageFile);

        _logger.LogInformation("News post {Id}: image changed by admin", postId);
        return SaveNewsOutcome.Done;
    }
}
