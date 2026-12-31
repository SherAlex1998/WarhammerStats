using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Database;

namespace WarhammerStats.Api.Services;

public static class RolePermissions
{
    private static readonly Dictionary<AccountRole, List<Permission>> ByRole = new()
    {
        [AccountRole.User] = [Permission.Book],
        [AccountRole.Admin] = [.. Enum.GetValues<Permission>()],
    };

    public static List<Permission> Of(AccountRole role)
    {
        return ByRole[role];
    }
}
