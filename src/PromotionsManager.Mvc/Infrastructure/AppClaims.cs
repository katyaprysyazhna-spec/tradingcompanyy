namespace PromotionsManager.Mvc.Infrastructure;

/// <summary>Назви claim-ів, які кладуться в cookie після входу.</summary>
public static class AppClaims
{
    public const string UserId = "promotions:user-id";
    public const string Login = "promotions:login";
    public const string FullName = "promotions:full-name";
    public const string RoleId = "promotions:role-id";
    public const string RoleName = "promotions:role-name";
}
