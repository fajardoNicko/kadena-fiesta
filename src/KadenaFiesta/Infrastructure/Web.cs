using System.Globalization;
using System.Security.Claims;
using KadenaFiesta.Domain;
using KadenaFiesta.Services;

namespace KadenaFiesta.Infrastructure;

public static class UserExtensions
{
    public static Actor? ToActor(this ClaimsPrincipal user)
    {
        if (user.Identity?.IsAuthenticated != true) return null;
        if (!int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id)) return null;
        return new Actor(id, user.Identity.Name ?? "", user.FindFirstValue(ClaimTypes.Role) ?? Roles.User);
    }

    public static bool IsKadenaAdmin(this ClaimsPrincipal user) => user.Identity?.IsAuthenticated == true && user.IsInRole(Roles.Admin);
}

public static class Fmt
{
    private static readonly CultureInfo Ph = CultureInfo.GetCultureInfo("en-PH");
    public static string Date(DateTime d) => d.ToString("MMM d, yyyy · h:mm tt", Ph);
}
