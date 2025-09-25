using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using WebApi.Enums;

namespace WebApi.Controllers;

[ApiController]
public abstract class BaseController : ControllerBase
{
    protected Guid? GetCurrentUserId()
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(ClaimTypes.Name);
        return Guid.TryParse(idStr, out var g) ? g : null;
    }

    protected bool IsAdmin() => User.IsInRole(UserRoles.Admin);

    protected static bool IsValidRole(string role) => UserRoles.IsValid(role);
}