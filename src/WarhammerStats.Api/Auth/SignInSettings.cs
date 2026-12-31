namespace WarhammerStats.Api.Auth;

public sealed record SignInSettings
{
    public TelegramSignInSettings Telegram { get; init; } = new();
}

public sealed record TelegramSignInSettings
{
    public string Authority { get; init; } = "https://oauth.telegram.org";
    public string ClientId { get; init; } = "";
    public string ClientSecret { get; init; } = "";

    public bool IsConfigured => ClientId.Length > 0 && ClientSecret.Length > 0;
}
