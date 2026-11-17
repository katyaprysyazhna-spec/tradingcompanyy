using Microsoft.EntityFrameworkCore;
using PromotionsManager.DAL.Ef;
using PromotionsManager.DAL.Entities;
using PromotionsManager.DAL.Interfaces;

namespace PromotionsManager.DAL.Tests;

[TestFixture]
public class PromotionProductDalTests : DalTestBase
{
    private IPromotionProductDal _dal = null!;

    [SetUp]
    public void SetUp() => _dal = new PromotionProductDal(Db);

    private PromotionProduct NewLink(decimal discount = 15m)
    {
        var promotion = NewPromotion();
        var product = NewProduct();
        var link = new PromotionProduct
        {
            PromotionId = promotion.PromotionId,
            ProductId = product.ProductId,
            DiscountPercent = discount
        };
        Db.PromotionProducts.Add(link);
        Db.SaveChanges();
        return link;
    }

    [Test]
    public void Add_NewLink_Saves()
    {
        var promotion = NewPromotion();
        var product = NewProduct();

        var link = _dal.Add(new PromotionProduct
        {
            PromotionId = promotion.PromotionId,
            ProductId = product.ProductId,
            DiscountPercent = 25m
        });

        Assert.That(
            Db.PromotionProducts.AsNoTracking().Any(x => x.PromotionId == link.PromotionId && x.ProductId == link.ProductId),
            Is.True);
    }

    [Test]
    public void GetById_Existing_ReturnsLink()
    {
        var link = NewLink(20m);

        var found = _dal.GetById(link.PromotionId, link.ProductId);

        Assert.That(found, Is.Not.Null);
        Assert.That(found!.DiscountPercent, Is.EqualTo(20m));
    }

    [Test]
    public void GetById_Missing_ReturnsNull()
    {
        Assert.That(_dal.GetById(-1, -1), Is.Null);
    }

    [Test]
    public void GetAll_ContainsAddedLink()
    {
        var link = NewLink();

        Assert.That(_dal.GetAll().Any(x => x.PromotionId == link.PromotionId && x.ProductId == link.ProductId), Is.True);
    }

    [Test]
    public void GetByPromotion_ReturnsLinksOfThatPromotion()
    {
        var link = NewLink();
        NewLink(); // зв'язок іншої акції

        var result = _dal.GetByPromotion(link.PromotionId);

        Assert.Multiple(() =>
        {
            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0].ProductId, Is.EqualTo(link.ProductId));
        });
    }

    [Test]
    public void Update_Existing_ChangesDiscount()
    {
        var link = NewLink(10m);

        var result = _dal.Update(new PromotionProduct
        {
            PromotionId = link.PromotionId,
            ProductId = link.ProductId,
            DiscountPercent = 40m
        });

        var stored = Db.PromotionProducts.AsNoTracking()
            .Single(x => x.PromotionId == link.PromotionId && x.ProductId == link.ProductId);
        Assert.Multiple(() =>
        {
            Assert.That(result, Is.True);
            Assert.That(stored.DiscountPercent, Is.EqualTo(40m));
        });
    }

    [Test]
    public void Update_Missing_ReturnsFalse()
    {
        Assert.That(_dal.Update(new PromotionProduct { PromotionId = -1, ProductId = -1, DiscountPercent = 5m }), Is.False);
    }

    [Test]
    public void Delete_Existing_RemovesLink()
    {
        var link = NewLink();

        var result = _dal.Delete(link.PromotionId, link.ProductId);

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.True);
            Assert.That(
                Db.PromotionProducts.AsNoTracking().Any(x => x.PromotionId == link.PromotionId && x.ProductId == link.ProductId),
                Is.False);
        });
    }

    [Test]
    public void Delete_Missing_ReturnsFalse()
    {
        Assert.That(_dal.Delete(-1, -1), Is.False);
    }
}
