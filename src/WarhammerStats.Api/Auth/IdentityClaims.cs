using System.Security.Claims;
using WarhammerStats.Api.Models;
using WarhammerStats.Database.Accounts;

namespace WarhammerStats.Api.Auth;

public static class IdentityClaims
{
    private const string Method = "method";
    private const string ExternalId = "external_id";
    private const string Nickname = "nickname";
    private const string Name = "name";

    public static ClaimsPrincipal ToPrincipal(ExternalIdentity identity)
    {
        var claims = new List<Claim>
        {
            new(Method, identity.Method),
            new(ExternalId, identity.ExternalId),
            new(Name, identity.Name),
        };
        if (identity.Nickname is not null) claims.Add(new Claim(Nickname, identity.Nickname));

        return new ClaimsPrincipal(new ClaimsIdentity(claims, AuthSchemes.Newcomer));
    }

    public static ExternalIdentity FromPrincipal(ClaimsPrincipal principal)
    {
        return new ExternalIdentity
        {
            Method = principal.FindFirstValue(Method)!,
            ExternalId = principal.FindFirstValue(ExternalId)!,
            Nickname = principal.FindFirstValue(Nickname),
            Name = principal.FindFirstValue(Name) ?? "",
        };
    }

    public static ExternalIdentity? FromTelegram(ClaimsPrincipal principal)
    {
        var telegramId = principal.FindFirstValue("id");
        if (string.IsNullOrEmpty(telegramId)) return null;

        var nickname = principal.FindFirstValue("preferred_username");
        return new ExternalIdentity
        {
            Method = SignInMethods.Telegram,
            ExternalId = telegramId,
            Nickname = string.IsNullOrEmpty(nickname) ? null : nickname.TrimStart('@'),
            Name = PlayerName.Clean(principal.FindFirstValue("name")),
        };
    }
}
