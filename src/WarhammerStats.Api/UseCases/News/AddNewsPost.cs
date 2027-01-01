using WarhammerStats.Api.Controllers.Requests.News;
using WarhammerStats.Api.Controllers.Responses.News;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Database.News;

namespace WarhammerStats.Api.UseCases.News;

public sealed class AddNewsPost
{
    private readonly NewsRepository _news;
    private readonly ILogger<AddNewsPost> _logger;

    public AddNewsPost(NewsRepository news, ILogger<AddNewsPost> logger)
    {
        _news = news;
        _logger = logger;
    }

    public async Task<NewsPostResponse> ExecuteAsync(NewsPostRequest request, CancellationToken cancellationToken)
    {
        var post = new NewsPostEntity { PublishedAt = DateTime.UtcNow, Title = request.Title, Text = request.Text };
        await _news.AddAsync(post, cancellationToken);

        _logger.LogInformation("News post {Id}: published by admin", post.Id);
        return NewsPostResponse.FromEntity(post);
    }
}
