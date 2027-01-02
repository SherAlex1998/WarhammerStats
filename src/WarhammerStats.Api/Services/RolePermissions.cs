using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Database.Accounts;

namespace WarhammerStats.Api.Services;

public static class RolePermissions
{
    private static readonly Dictionary<AccountRole, List<Permission>> ByRole = new()
    {
        [AccountRole.User] = [Permission.Book],
        [AccountRole.Admin] = Enum.GetValues<Permission>().ToList(),
    };

    public static List<Permission> Of(AccountRole role)
    {
        return ByRole[role];
    }
}
