using PromotionsManager.BL.Models;
using PromotionsManager.DAL.Interfaces;

namespace PromotionsManager.BL.Services;

public sealed class AuthService : IAuthService
{
    private readonly IUserDal _users;
    private readonly IRoleDal _roles;
    private readonly IUserSession _session;

    public AuthService(IUserDal users, IRoleDal roles, IUserSession session)
    {
        _users = users;
        _roles = roles;
        _session = session;
    }

    public UserInfo Login(string login, string password)
    {
        var info = Authenticate(login, password);

        if (info.RoleId != RoleIds.PromotionManager)
        {
            throw new BusinessRuleException(
                "Вашій ролі не надано доступ до цього застосунку. Увійдіть як менеджер акцій.");
        }

        _session.SignIn(info);
        return info;
    }

    public UserInfo Authenticate(string login, string password)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
        {
            throw new BusinessRuleException("Введіть логін і пароль.");
        }

        var user = _users.GetByLogin(login.Trim());
        if (user is null
            || !user.IsActive
            || !PasswordHasher.Verify(password, user.PasswordHash, user.PasswordSalt))
        {
            throw new BusinessRuleException("Невірний логін або пароль.");
        }

        var role = _roles.GetById(user.RoleId);
        return new UserInfo(
            user.UserId,
            user.Login,
            $"{Capitalize(user.FirstName)} {Capitalize(user.LastName)}".Trim(),
            user.RoleId,
            role?.Name ?? string.Empty);
    }

    public void Logout() => _session.SignOut();

    private static string Capitalize(string value) =>
        string.IsNullOrEmpty(value) ? value : char.ToUpperInvariant(value[0]) + value[1..];
}
