using PromotionsManager.BL.Models;

namespace PromotionsManager.BL.Services;

/// <summary>Поточний авторизований користувач.</summary>
public interface IUserSession
{
    UserInfo? CurrentUser { get; }
    bool IsAuthenticated { get; }
    void SignIn(UserInfo user);
    void SignOut();
    bool IsInRole(int roleId);
}
