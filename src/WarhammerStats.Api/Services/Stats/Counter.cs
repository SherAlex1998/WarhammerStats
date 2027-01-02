namespace WarhammerStats.Api.Services.Stats;

public sealed class Counter<TItem> where TItem : notnull
{
    private readonly Dictionary<TItem, int> _counts = new();

    public int ItemCount => _counts.Count;

    public void Add(TItem item)
    {
        _counts[item] = GetCount(item) + 1;
    }

    public int GetCount(TItem item)
    {
        return _counts.GetValueOrDefault(item);
    }

    public List<TItem> GetMostFrequent()
    {
        return _counts.Keys
            .OrderByDescending(item => _counts[item])
            .ThenBy(item => item)
            .ToList();
    }
}
