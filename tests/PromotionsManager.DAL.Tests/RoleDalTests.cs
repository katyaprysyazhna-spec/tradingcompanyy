using Microsoft.EntityFrameworkCore;
using PromotionsManager.DAL.Ef;
using PromotionsManager.DAL.Entities;
using PromotionsManager.DAL.Interfaces;

namespace PromotionsManager.DAL.Tests;

[TestFixture]
public class RoleDalTests : DalTestBase
{
    private IRoleDal _dal = null!;

    [SetUp]
    public void SetUp() => _dal = new RoleDal(Db);

    [Test]
    public void Add_NewRole_AssignsIdAndSaves()
    {
        var role = _dal.Add(new Role { Name = "role-" + Uniq() });

        Assert.Multiple(() =>
        {
            Assert.That(role.RoleId, Is.GreaterThan(0));
            Assert.That(Db.Roles.AsNoTracking().Any(r => r.RoleId == role.RoleId), Is.True);
        });
    }

    [Test]
    public void GetById_Existing_ReturnsRole()
    {
        var role = NewRole();

        var found = _dal.GetById(role.RoleId);

        Assert.That(found, Is.Not.Null);
        Assert.That(found!.Name, Is.EqualTo(role.Name));
    }

    [Test]
    public void GetById_Missing_ReturnsNull()
    {
        Assert.That(_dal.GetById(-1), Is.Null);
    }

    [Test]
    public void GetAll_ContainsAddedRole()
    {
        var role = NewRole();

        Assert.That(_dal.GetAll().Any(r => r.RoleId == role.RoleId), Is.True);
    }

    [Test]
    public void Update_Existing_ChangesName()
    {
        var role = NewRole();
        var newName = "changed-" + Uniq();

        var result = _dal.Update(new Role { RoleId = role.RoleId, Name = newName });

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.True);
            Assert.That(Db.Roles.AsNoTracking().Single(r => r.RoleId == role.RoleId).Name, Is.EqualTo(newName));
        });
    }

    [Test]
    public void Update_Missing_ReturnsFalse()
    {
        Assert.That(_dal.Update(new Role { RoleId = -1, Name = "x" }), Is.False);
    }

    [Test]
    public void Delete_Existing_RemovesRole()
    {
        var role = NewRole();

        var result = _dal.Delete(role.RoleId);

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.True);
            Assert.That(Db.Roles.AsNoTracking().Any(r => r.RoleId == role.RoleId), Is.False);
        });
    }

    [Test]
    public void Delete_Missing_ReturnsFalse()
    {
        Assert.That(_dal.Delete(-1), Is.False);
    }
}
