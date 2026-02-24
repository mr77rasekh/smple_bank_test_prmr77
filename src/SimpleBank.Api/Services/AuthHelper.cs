using System.Security.Claims;

namespace SimpleBank.Api.Services;

public static class AuthHelper
{
    public static long? GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return long.TryParse(value, out var id) ? id : null;
    }
}
