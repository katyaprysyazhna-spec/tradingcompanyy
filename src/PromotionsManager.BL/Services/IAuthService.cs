using PromotionsManager.BL.Models;

namespace PromotionsManager.BL.Services;

public interface IAuthService
{
    /// <summary>Перевіряє логін/пароль і відкриває сесію. Кидає <see cref="BusinessRuleException"/>.</summary>
    UserInfo Login(string login, string password);

    void Logout();
}
