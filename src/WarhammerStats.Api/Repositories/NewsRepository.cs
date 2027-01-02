using Microsoft.EntityFrameworkCore;
using WarhammerStats.Database;
using WarhammerStats.Database.News;

namespace WarhammerStats.Api.Repositories;

public sealed class NewsRepository
{
    private readonly StatsDbContext _db;

    public NewsRepository(StatsDbContext db)
    {
        _db = db;
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken)
    {
        return await _db.NewsPosts.CountAsync(cancellationToken);
    }

    public async Task<List<NewsPostEntity>> GetPageAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        return await _db.NewsPosts
            .AsNoTracking()
            .OrderByDescending(row => row.PublishedAt)
            .ThenByDescending(row => row.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<NewsPostEntity?> FindAsync(long postId, CancellationToken cancellationToken)
    {
        return await _db.NewsPosts.AsNoTracking().SingleOrDefaultAsync(row => row.Id == postId, cancellationToken);
    }

    public async Task AddAsync(NewsPostEntity post, CancellationToken cancellationToken)
    {
        _db.NewsPosts.Add(post);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> TryUpdateAsync(long postId, string title, string text, CancellationToken cancellationToken)
    {
        var changedRows = await _db.NewsPosts
            .Where(row => row.Id == postId)
            .ExecuteUpdateAsync(update => update
                .SetProperty(row => row.Title, title)
                .SetProperty(row => row.Text, text), cancellationToken);

        return changedRows > 0;
    }

    public async Task ChangeImageAsync(long postId, string? imageFile, CancellationToken cancellationToken)
    {
        await _db.NewsPosts
            .Where(row => row.Id == postId)
            .ExecuteUpdateAsync(update => update.SetProperty(row => row.ImageFile, imageFile), cancellationToken);
    }

    public async Task DeleteAsync(long postId, CancellationToken cancellationToken)
    {
        await _db.NewsPosts.Where(row => row.Id == postId).ExecuteDeleteAsync(cancellationToken);
    }
}
