using Microsoft.AspNetCore.Authorization;
using WarhammerStats.Api.Models.Enums;

namespace WarhammerStats.Api.Auth;

public sealed class RequirePermissionAttribute : AuthorizeAttribute
{
    public RequirePermissionAttribute(Permission permission) : base(permission.ToString())
    {
    }
}
