using System.Globalization;
using System.Security.Claims;
using WarhammerStats.Api.Models.Enums;

namespace WarhammerStats.Api.Auth;

public static class SessionPrincipal
{
    public const string PermissionClaim = "permission";

    public static ClaimsPrincipal Build(long accountId)
    {
        return Build(accountId, []);
    }

    public static ClaimsPrincipal Build(long accountId, List<Permission> permissions)
    {
        var claims = new List<Claim> { BuildIdClaim(accountId) };
        foreach (var permission in permissions)
        {
            claims.Add(BuildPermissionClaim(permission));
        }

        return new ClaimsPrincipal(new ClaimsIdentity(claims, AuthSchemes.Session));
    }

    public static long GetAccountId(this ClaimsPrincipal principal)
    {
        return long.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!, CultureInfo.InvariantCulture);
    }

    public static bool HasPermission(this ClaimsPrincipal principal, Permission permission)
    {
        return principal.HasClaim(PermissionClaim, permission.ToString());
    }

    private static Claim BuildIdClaim(long accountId)
    {
        return new Claim(ClaimTypes.NameIdentifier, accountId.ToString(CultureInfo.InvariantCulture));
    }

    private static Claim BuildPermissionClaim(Permission permission)
    {
        return new Claim(PermissionClaim, permission.ToString());
    }
}
