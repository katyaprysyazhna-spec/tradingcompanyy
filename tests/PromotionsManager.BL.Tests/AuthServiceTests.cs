using Moq;
using PromotionsManager.BL.Services;
using PromotionsManager.DAL.Entities;
using PromotionsManager.DAL.Interfaces;

namespace PromotionsManager.BL.Tests;

[TestFixture]
public class AuthServiceTests
{
    private Mock<IUserDal> _users = null!;
    private Mock<IRoleDal> _roles = null!;
    private UserSession _session = null!;
    private AuthService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _users = new Mock<IUserDal>();
        _roles = new Mock<IRoleDal>();
        _roles.Setup(r => r.GetById(RoleIds.PromotionManager))
            .Returns(new Role { RoleId = RoleIds.PromotionManager, Name = "менеджер акцій" });
        _session = new UserSession();
        _service = new AuthService(_users.Object, _roles.Object, _session);
    }

    private static User MakeUser(string password, int roleId = RoleIds.PromotionManager, bool isActive = true)
    {
        var salt = Guid.NewGuid();
        return new User
        {
            UserId = 5,
            Login = "promo",
            PasswordSalt = salt,
            PasswordHash = PasswordHasher.Hash(password, salt),
            FirstName = "ірина",
            LastName = "мельник",
            RoleId = roleId,
            IsActive = isActive
        };
    }

    [Test]
    public void Login_ValidCredentials_OpensSession()
    {
        _users.Setup(u => u.GetByLogin("promo")).Returns(MakeUser("Pass1234"));

        var info = _service.Login("promo", "Pass1234");

        Assert.Multiple(() =>
        {
            Assert.That(info.UserId, Is.EqualTo(5));
            Assert.That(info.FullName, Is.EqualTo("Ірина Мельник"));
            Assert.That(info.RoleName, Is.EqualTo("менеджер акцій"));
            Assert.That(_session.IsAuthenticated, Is.True);
            Assert.That(_session.IsInRole(RoleIds.PromotionManager), Is.True);
        });
    }

    [Test]
    public void Login_WrongPassword_ThrowsAndNoSession()
    {
        _users.Setup(u => u.GetByLogin("promo")).Returns(MakeUser("Pass1234"));

        Assert.Throws<BusinessRuleException>(() => _service.Login("promo", "wrong"));
        Assert.That(_session.IsAuthenticated, Is.False);
    }

    [Test]
    public void Login_UnknownUser_Throws()
    {
        _users.Setup(u => u.GetByLogin(It.IsAny<string>())).Returns((User?)null);

        Assert.Throws<BusinessRuleException>(() => _service.Login("nobody", "Pass1234"));
    }

    [Test]
    public void Login_InactiveUser_Throws()
    {
        _users.Setup(u => u.GetByLogin("promo")).Returns(MakeUser("Pass1234", isActive: false));

        Assert.Throws<BusinessRuleException>(() => _service.Login("promo", "Pass1234"));
    }

    [Test]
    public void Login_OtherRole_IsDenied()
    {
        _users.Setup(u => u.GetByLogin("promo")).Returns(MakeUser("Pass1234", RoleIds.Administrator));

        var ex = Assert.Throws<BusinessRuleException>(() => _service.Login("promo", "Pass1234"));

        Assert.That(ex!.Message, Does.Contain("доступ"));
        Assert.That(_session.IsAuthenticated, Is.False);
    }

    [TestCase("", "pass")]
    [TestCase("promo", "")]
    [TestCase("   ", "pass")]
    public void Login_EmptyFields_Throws(string login, string password)
    {
        Assert.Throws<BusinessRuleException>(() => _service.Login(login, password));
        _users.Verify(u => u.GetByLogin(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void Authenticate_OtherRole_ReturnsUserWithoutOpeningSession()
    {
        _users.Setup(u => u.GetByLogin("promo")).Returns(MakeUser("Pass1234", RoleIds.Administrator));

        var info = _service.Authenticate("promo", "Pass1234");

        Assert.Multiple(() =>
        {
            Assert.That(info.RoleId, Is.EqualTo(RoleIds.Administrator));
            Assert.That(info.FullName, Is.EqualTo("Ірина Мельник"));
            Assert.That(_session.IsAuthenticated, Is.False);
        });
    }

    [Test]
    public void Authenticate_WrongPassword_Throws()
    {
        _users.Setup(u => u.GetByLogin("promo")).Returns(MakeUser("Pass1234"));

        Assert.Throws<BusinessRuleException>(() => _service.Authenticate("promo", "wrong"));
    }

    [Test]
    public void Authenticate_InactiveUser_Throws()
    {
        _users.Setup(u => u.GetByLogin("promo")).Returns(MakeUser("Pass1234", isActive: false));

        Assert.Throws<BusinessRuleException>(() => _service.Authenticate("promo", "Pass1234"));
    }

    [Test]
    public void Authenticate_EmptyFields_Throws()
    {
        Assert.Throws<BusinessRuleException>(() => _service.Authenticate("", ""));
        _users.Verify(u => u.GetByLogin(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void Logout_ClearsSession()
    {
        _users.Setup(u => u.GetByLogin("promo")).Returns(MakeUser("Pass1234"));
        _service.Login("promo", "Pass1234");

        _service.Logout();

        Assert.That(_session.IsAuthenticated, Is.False);
    }

    [Test]
    public void PasswordHasher_SamePasswordAndSalt_GivesSameHash()
    {
        var salt = Guid.NewGuid();

        Assert.Multiple(() =>
        {
            Assert.That(PasswordHasher.Hash("abc", salt), Is.EqualTo(PasswordHasher.Hash("abc", salt)));
            Assert.That(PasswordHasher.Hash("abc", salt), Is.Not.EqualTo(PasswordHasher.Hash("abd", salt)));
        });
    }
}
