using PromotionsManager.BL.Models;

namespace PromotionsManager.BL.Services;

public interface IAuthService
{
    /// <summary>Перевіряє логін/пароль і відкриває сесію. Кидає <see cref="BusinessRuleException"/>.</summary>
    UserInfo Login(string login, string password);

    /// <summary>
    /// Перевіряє логін/пароль, але НЕ відкриває сесію й НЕ перевіряє роль.
    /// Використовується веб-застосунком: увійти можуть усі ролі, а права перевіряє авторизація.
    /// </summary>
    UserInfo Authenticate(string login, string password);

    void Logout();
}
