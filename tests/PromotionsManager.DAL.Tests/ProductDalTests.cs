using Microsoft.EntityFrameworkCore;
using PromotionsManager.DAL.Ef;
using PromotionsManager.DAL.Entities;
using PromotionsManager.DAL.Interfaces;

namespace PromotionsManager.DAL.Tests;

[TestFixture]
public class ProductDalTests : DalTestBase
{
    private IProductDal _dal = null!;

    [SetUp]
    public void SetUp() => _dal = new ProductDal(Db);

    [Test]
    public void Add_NewProduct_AssignsIdAndSaves()
    {
        var category = NewCategory();

        var product = _dal.Add(new Product
        {
            CategoryId = category.CategoryId,
            Name = "product-" + Uniq(),
            PurchasePrice = 100m,
            SalePrice = 150m,
            IsBlocked = false
        });

        Assert.Multiple(() =>
        {
            Assert.That(product.ProductId, Is.GreaterThan(0));
            Assert.That(Db.Products.AsNoTracking().Any(p => p.ProductId == product.ProductId), Is.True);
        });
    }

    [Test]
    public void GetById_Existing_ReturnsProduct()
    {
        var product = NewProduct();

        var found = _dal.GetById(product.ProductId);

        Assert.That(found, Is.Not.Null);
        Assert.That(found!.SalePrice, Is.EqualTo(15m));
    }

    [Test]
    public void GetById_Missing_ReturnsNull()
    {
        Assert.That(_dal.GetById(-1), Is.Null);
    }

    [Test]
    public void GetAll_ContainsAddedProduct()
    {
        var product = NewProduct();

        Assert.That(_dal.GetAll().Any(p => p.ProductId == product.ProductId), Is.True);
    }

    [Test]
    public void GetByCategory_ReturnsOnlyProductsOfThatCategory()
    {
        var product = NewProduct();
        NewProduct(); // товар з іншої категорії

        var result = _dal.GetByCategory(product.CategoryId);

        Assert.Multiple(() =>
        {
            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0].ProductId, Is.EqualTo(product.ProductId));
        });
    }

    [Test]
    public void Update_Existing_ChangesPriceAndBlocked()
    {
        var product = NewProduct();

        var result = _dal.Update(new Product
        {
            ProductId = product.ProductId,
            CategoryId = product.CategoryId,
            Name = product.Name,
            PurchasePrice = 20m,
            SalePrice = 30m,
            IsBlocked = true
        });

        var stored = Db.Products.AsNoTracking().Single(p => p.ProductId == product.ProductId);
        Assert.Multiple(() =>
        {
            Assert.That(result, Is.True);
            Assert.That(stored.SalePrice, Is.EqualTo(30m));
            Assert.That(stored.IsBlocked, Is.True);
        });
    }

    [Test]
    public void Update_Missing_ReturnsFalse()
    {
        var category = NewCategory();

        var result = _dal.Update(new Product { ProductId = -1, CategoryId = category.CategoryId, Name = "x" });

        Assert.That(result, Is.False);
    }

    [Test]
    public void Delete_Existing_RemovesProduct()
    {
        var product = NewProduct();

        var result = _dal.Delete(product.ProductId);

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.True);
            Assert.That(Db.Products.AsNoTracking().Any(p => p.ProductId == product.ProductId), Is.False);
        });
    }

    [Test]
    public void Delete_Missing_ReturnsFalse()
    {
        Assert.That(_dal.Delete(-1), Is.False);
    }
}
