using Microsoft.EntityFrameworkCore;
using PromotionsManager.DAL.Ef;
using PromotionsManager.DAL.Entities;
using PromotionsManager.DAL.Interfaces;

namespace PromotionsManager.DAL.Tests;

[TestFixture]
public class CategoryDalTests : DalTestBase
{
    private ICategoryDal _dal = null!;

    [SetUp]
    public void SetUp() => _dal = new CategoryDal(Db);

    [Test]
    public void Add_NewCategory_AssignsIdAndSaves()
    {
        var category = _dal.Add(new Category { Name = "category-" + Uniq() });

        Assert.Multiple(() =>
        {
            Assert.That(category.CategoryId, Is.GreaterThan(0));
            Assert.That(Db.Categories.AsNoTracking().Any(c => c.CategoryId == category.CategoryId), Is.True);
        });
    }

    [Test]
    public void GetById_Existing_ReturnsCategory()
    {
        var category = NewCategory();

        var found = _dal.GetById(category.CategoryId);

        Assert.That(found, Is.Not.Null);
        Assert.That(found!.Name, Is.EqualTo(category.Name));
    }

    [Test]
    public void GetById_Missing_ReturnsNull()
    {
        Assert.That(_dal.GetById(-1), Is.Null);
    }

    [Test]
    public void GetAll_ContainsAddedCategory()
    {
        var category = NewCategory();

        Assert.That(_dal.GetAll().Any(c => c.CategoryId == category.CategoryId), Is.True);
    }

    [Test]
    public void Update_Existing_ChangesName()
    {
        var category = NewCategory();
        var newName = "changed-" + Uniq();

        var result = _dal.Update(new Category { CategoryId = category.CategoryId, Name = newName });

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.True);
            Assert.That(Db.Categories.AsNoTracking().Single(c => c.CategoryId == category.CategoryId).Name, Is.EqualTo(newName));
        });
    }

    [Test]
    public void Update_Missing_ReturnsFalse()
    {
        Assert.That(_dal.Update(new Category { CategoryId = -1, Name = "x" }), Is.False);
    }

    [Test]
    public void Delete_Existing_RemovesCategory()
    {
        var category = NewCategory();

        var result = _dal.Delete(category.CategoryId);

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.True);
            Assert.That(Db.Categories.AsNoTracking().Any(c => c.CategoryId == category.CategoryId), Is.False);
        });
    }

    [Test]
    public void Delete_Missing_ReturnsFalse()
    {
        Assert.That(_dal.Delete(-1), Is.False);
    }
}
