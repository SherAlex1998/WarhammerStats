using WarhammerStats.Api.Services;
using WarhammerStats.Database.News;

namespace WarhammerStats.Api.Controllers.Responses.News;

public sealed record NewsPostResponse
{
    public required long Id { get; init; }
    public required DateTime PublishedAt { get; init; }
    public required string Title { get; init; }
    public required string Text { get; init; }
    public required string? ImageUrl { get; init; }

    public static NewsPostResponse FromEntity(NewsPostEntity row)
    {
        return new NewsPostResponse
        {
            Id = row.Id,
            PublishedAt = row.PublishedAt,
            Title = row.Title,
            Text = row.Text,
            ImageUrl = ImageFolder.News.FindUrl(row.ImageFile),
        };
    }
}
