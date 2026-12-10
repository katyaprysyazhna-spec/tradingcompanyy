using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using PromotionsManager.BL;

namespace PromotionsManager.Mvc.Infrastructure;

public static class AuthorizationPolicies
{
    /// <summary>Політика: тільки роль «менеджер акцій».</summary>
    public const string PromotionManager = "PromotionManager";

    /// <summary>Реєструє політики (викликається з Program.cs і з тестів).</summary>
    public static void Configure(AuthorizationOptions options)
    {
        options.AddPolicy(PromotionManager, policy =>
            policy.RequireAuthenticatedUser()
                  .RequireClaim(AppClaims.RoleId, RoleIds.PromotionManager.ToString(CultureInfo.InvariantCulture)));
    }
}
