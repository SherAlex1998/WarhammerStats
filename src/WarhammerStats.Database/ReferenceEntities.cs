namespace WarhammerStats.Database;

public sealed class FactionEntity
{
    public string Id { get; set; } = "";
    public string SystemId { get; set; } = "";
    public string Name { get; set; } = "";

    public string Group { get; set; } = "";

    public string? ParentId { get; set; }

    public int SortOrder { get; set; }
}

public sealed class FactionAliasEntity
{
    public int Id { get; set; }
    public string FactionId { get; set; } = "";
    public string Alias { get; set; } = "";
}

public sealed class GameSystemEntity
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";

    public int SortOrder { get; set; }
}

public sealed class MessageStatusEntity
{
    public MessageStatus Id { get; set; }

    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
}

public sealed class SystemAliasEntity
{
    public int Id { get; set; }
    public string SystemId { get; set; } = "";
    public string Alias { get; set; } = "";
}

public sealed class GameWeekdayEntity
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";

    public int SortOrder { get; set; }
}

public sealed class WeekdayAliasEntity
{
    public int Id { get; set; }
    public string WeekdayId { get; set; } = "";
    public string Alias { get; set; } = "";
}
