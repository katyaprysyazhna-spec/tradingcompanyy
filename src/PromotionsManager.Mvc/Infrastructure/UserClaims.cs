using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using PromotionsManager.BL;
using PromotionsManager.BL.Models;

namespace PromotionsManager.Mvc.Infrastructure;

/// <summary>Перетворення користувача бізнес-логіки в claims (cookie) і назад.</summary>
public static class UserClaims
{
    public static ClaimsPrincipal CreatePrincipal(UserInfo user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString(CultureInfo.InvariantCulture)),
            new(ClaimTypes.Name, user.Login),
            new(AppClaims.UserId, user.UserId.ToString(CultureInfo.InvariantCulture)),
            new(AppClaims.Login, user.Login),
            new(AppClaims.FullName, user.FullName),
            new(AppClaims.RoleId, user.RoleId.ToString(CultureInfo.InvariantCulture)),
            new(AppClaims.RoleName, user.RoleName)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return new ClaimsPrincipal(identity);
    }

    /// <summary>Повертає користувача з claims або null, якщо вхід не виконано.</summary>
    public static UserInfo? ToUserInfo(ClaimsPrincipal? principal)
    {
        if (principal is null || principal.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        var userId = Value(principal, AppClaims.UserId);
        var roleId = Value(principal, AppClaims.RoleId);
        if (!int.TryParse(userId, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id)
            || !int.TryParse(roleId, NumberStyles.Integer, CultureInfo.InvariantCulture, out var role))
        {
            return null;
        }

        return new UserInfo(
            id,
            Value(principal, AppClaims.Login) ?? string.Empty,
            Value(principal, AppClaims.FullName) ?? string.Empty,
            role,
            Value(principal, AppClaims.RoleName) ?? string.Empty);
    }

    private static string? Value(ClaimsPrincipal principal, string type) => principal.FindFirst(type)?.Value;

    public static bool IsPromotionManager(this ClaimsPrincipal principal) =>
        principal.HasClaim(AppClaims.RoleId, RoleIds.PromotionManager.ToString(CultureInfo.InvariantCulture));

    public static string GetFullName(this ClaimsPrincipal principal) =>
        Value(principal, AppClaims.FullName) ?? string.Empty;

    public static string GetRoleName(this ClaimsPrincipal principal) =>
        Value(principal, AppClaims.RoleName) ?? string.Empty;
}
