namespace WarhammerStats.Database;

public enum AccountRole
{
    User,
    Admin,
}

public sealed class AccountEntity
{
    public long Id { get; set; }

    public string Name { get; set; } = "";

    public string NameKey { get; set; } = "";

    public bool ShowsNick { get; set; }

    public AccountRole Role { get; set; }

    public DateTime CreatedAt { get; set; }
}

public sealed class SignInEntity
{
    public long Id { get; set; }
    public long AccountId { get; set; }

    public string Method { get; set; } = "";
    public string ExternalId { get; set; } = "";

    public string? Nick { get; set; }
}
