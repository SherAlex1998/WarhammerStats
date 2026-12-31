using System.Security.Claims;
using WarhammerStats.Api.Models;
using WarhammerStats.Api.Services;

namespace WarhammerStats.Api.Auth;

public static class IdentityClaims
{
    private const string Method = "method";
    private const string ExternalId = "external_id";
    private const string Nick = "nick";
    private const string Name = "name";

    public static ClaimsPrincipal ToPrincipal(ExternalIdentity identity)
    {
        var claims = new List<Claim>
        {
            new(Method, identity.Method),
            new(ExternalId, identity.ExternalId),
            new(Name, identity.Name),
        };
        if (identity.Nick is not null) claims.Add(new Claim(Nick, identity.Nick));

        return new ClaimsPrincipal(new ClaimsIdentity(claims, AuthSchemes.Newcomer));
    }

    public static ExternalIdentity FromPrincipal(ClaimsPrincipal principal)
    {
        return new ExternalIdentity
        {
            Method = principal.FindFirstValue(Method)!,
            ExternalId = principal.FindFirstValue(ExternalId)!,
            Nick = principal.FindFirstValue(Nick),
            Name = principal.FindFirstValue(Name) ?? "",
        };
    }

    public static ExternalIdentity? FromTelegram(ClaimsPrincipal principal)
    {
        var telegramId = principal.FindFirstValue("id");
        if (string.IsNullOrEmpty(telegramId)) return null;

        var nick = principal.FindFirstValue("preferred_username");
        return new ExternalIdentity
        {
            Method = SignInMethods.Telegram,
            ExternalId = telegramId,
            Nick = string.IsNullOrEmpty(nick) ? null : nick.TrimStart('@'),
            Name = PlayerName.Clean(principal.FindFirstValue("name")),
        };
    }
}
