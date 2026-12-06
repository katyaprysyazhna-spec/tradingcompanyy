using PromotionsManager.BL.Models;

namespace PromotionsManager.BL.Services;

public sealed class UserSession : IUserSession
{
    public UserInfo? CurrentUser { get; private set; }

    public bool IsAuthenticated => CurrentUser is not null;

    public void SignIn(UserInfo user)
    {
        CurrentUser = user ?? throw new ArgumentNullException(nameof(user));
    }

    public void SignOut()
    {
        CurrentUser = null;
    }

    public bool IsInRole(int roleId) => CurrentUser?.RoleId == roleId;
}
