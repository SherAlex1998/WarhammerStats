namespace WarhammerStats.Database.Club;

public sealed class ClubTableEntity
{
    public int Number { get; set; }

    public string? ImageFile { get; set; }

    public bool IsHidden { get; set; }
}
