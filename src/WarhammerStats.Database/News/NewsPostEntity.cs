namespace WarhammerStats.Database.News;

public sealed class NewsPostEntity
{
    public long Id { get; set; }

    public DateTime PublishedAt { get; set; }

    public string Title { get; set; } = "";
    public string Text { get; set; } = "";

    public string? ImageFile { get; set; }
}
