using Microsoft.EntityFrameworkCore;
using PromotionsManager.DAL.Ef;
using PromotionsManager.DAL.Entities;
using PromotionsManager.DAL.Interfaces;

namespace PromotionsManager.DAL.Tests;

[TestFixture]
public class UserDalTests : DalTestBase
{
    private IUserDal _dal = null!;

    [SetUp]
    public void SetUp() => _dal = new UserDal(Db);

    [Test]
    public void Add_NewUser_AssignsIdAndSaves()
    {
        var role = NewRole();

        var user = _dal.Add(new User
        {
            Login = "user-" + Uniq(),
            PasswordHash = new byte[] { 9, 9 },
            PasswordSalt = Guid.NewGuid(),
            FirstName = "Ivan",
            LastName = "Petrenko",
            Email = "ivan@example.com",
            RoleId = role.RoleId,
            IsActive = true
        });

        Assert.Multiple(() =>
        {
            Assert.That(user.UserId, Is.GreaterThan(0));
            Assert.That(Db.Users.AsNoTracking().Any(u => u.UserId == user.UserId), Is.True);
        });
    }

    [Test]
    public void GetById_Existing_ReturnsUser()
    {
        var user = NewUser();

        var found = _dal.GetById(user.UserId);

        Assert.That(found, Is.Not.Null);
        Assert.That(found!.Login, Is.EqualTo(user.Login));
    }

    [Test]
    public void GetById_Missing_ReturnsNull()
    {
        Assert.That(_dal.GetById(-1), Is.Null);
    }

    [Test]
    public void GetByLogin_Existing_ReturnsUser()
    {
        var user = NewUser();

        var found = _dal.GetByLogin(user.Login);

        Assert.That(found, Is.Not.Null);
        Assert.That(found!.UserId, Is.EqualTo(user.UserId));
    }

    [Test]
    public void GetByLogin_Missing_ReturnsNull()
    {
        Assert.That(_dal.GetByLogin("no-such-login-" + Uniq()), Is.Null);
    }

    [Test]
    public void GetAll_ContainsAddedUser()
    {
        var user = NewUser();

        Assert.That(_dal.GetAll().Any(u => u.UserId == user.UserId), Is.True);
    }

    [Test]
    public void Update_Existing_ChangesFields()
    {
        var user = NewUser();

        var result = _dal.Update(new User
        {
            UserId = user.UserId,
            Login = user.Login,
            PasswordHash = user.PasswordHash,
            PasswordSalt = user.PasswordSalt,
            FirstName = "Changed",
            LastName = user.LastName,
            Email = user.Email,
            RoleId = user.RoleId,
            IsActive = false
        });

        var stored = Db.Users.AsNoTracking().Single(u => u.UserId == user.UserId);
        Assert.Multiple(() =>
        {
            Assert.That(result, Is.True);
            Assert.That(stored.FirstName, Is.EqualTo("Changed"));
            Assert.That(stored.IsActive, Is.False);
        });
    }

    [Test]
    public void Update_Missing_ReturnsFalse()
    {
        var role = NewRole();

        var result = _dal.Update(new User
        {
            UserId = -1,
            Login = "x",
            PasswordHash = new byte[] { 1 },
            FirstName = "x",
            LastName = "x",
            Email = "x@example.com",
            RoleId = role.RoleId
        });

        Assert.That(result, Is.False);
    }

    [Test]
    public void Delete_Existing_RemovesUser()
    {
        var user = NewUser();

        var result = _dal.Delete(user.UserId);

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.True);
            Assert.That(Db.Users.AsNoTracking().Any(u => u.UserId == user.UserId), Is.False);
        });
    }

    [Test]
    public void Delete_Missing_ReturnsFalse()
    {
        Assert.That(_dal.Delete(-1), Is.False);
    }
}
