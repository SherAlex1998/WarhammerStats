namespace WarhammerStats.Database.Accounts;

public sealed class SignInEntity
{
    public long Id { get; set; }
    public long AccountId { get; set; }

    public string Method { get; set; } = "";
    public string? ExternalId { get; set; }

    public string? Nickname { get; set; }
}
