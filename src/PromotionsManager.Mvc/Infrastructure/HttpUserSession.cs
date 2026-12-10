using PromotionsManager.BL.Models;
using PromotionsManager.BL.Services;

namespace PromotionsManager.Mvc.Infrastructure;

/// <summary>
/// Реалізація <see cref="IUserSession"/> для веб-застосунку: поточний користувач береться з cookie
/// (claims) конкретного запиту. Так сервіси бізнес-логіки не залежать від ASP.NET.
/// </summary>
public sealed class HttpUserSession : IUserSession
{
    private readonly IHttpContextAccessor _accessor;

    public HttpUserSession(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    public UserInfo? CurrentUser => UserClaims.ToUserInfo(_accessor.HttpContext?.User);

    public bool IsAuthenticated => CurrentUser is not null;

    public bool IsInRole(int roleId) => CurrentUser?.RoleId == roleId;

    public void SignIn(UserInfo user) =>
        throw new NotSupportedException("У веб-застосунку вхід виконується через cookie-автентифікацію (AccountController).");

    public void SignOut() =>
        throw new NotSupportedException("У веб-застосунку вихід виконується через cookie-автентифікацію (AccountController).");
}
