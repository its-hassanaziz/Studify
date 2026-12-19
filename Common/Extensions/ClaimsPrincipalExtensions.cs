using System.Security.Claims;
using Studify.Common.Exceptions;

namespace Studify.Common.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int? GetUserIdOrNull(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var id) ? id : null;
    }

    public static int GetUserId(this ClaimsPrincipal user)
    {
        return user.GetUserIdOrNull() ?? throw new UnauthorizedException("You must be signed in.");
    }

    public static bool IsAdmin(this ClaimsPrincipal user) => user.IsInRole(AppConstants.Roles.Admin);

    public static bool IsStudent(this ClaimsPrincipal user) => user.IsInRole(AppConstants.Roles.Student);
}
