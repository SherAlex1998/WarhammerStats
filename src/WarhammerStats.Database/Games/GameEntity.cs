namespace WarhammerStats.Database.Games;

public sealed class GameEntity
{
    public long Id { get; set; }

    public long? MessageId { get; set; }
    public long? CreatedByAccountId { get; set; }

    public GameStatus Status { get; set; }
    public DateTime BookedAt { get; set; }

    public DateOnly GameDate { get; set; }

    public int? TableNumber { get; set; }
    public string? SystemId { get; set; }

    public int? Points { get; set; }
    public int? OpponentsNeeded { get; set; }

    public bool IsCorrected { get; set; }
}
