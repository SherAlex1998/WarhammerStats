namespace WarhammerStats.Database.Accounts;

public sealed class AccountEntity
{
    public long Id { get; set; }

    public string Name { get; set; } = "";

    public string NameKey { get; set; } = "";

    public bool ShowsNickname { get; set; }

    public AccountRole Role { get; set; }

    public DateTime? RegisteredAt { get; set; }
}
