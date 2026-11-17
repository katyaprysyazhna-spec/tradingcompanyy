using Microsoft.EntityFrameworkCore;
using PromotionsManager.DAL.Ef;
using PromotionsManager.DAL.Entities;
using PromotionsManager.DAL.Interfaces;

namespace PromotionsManager.DAL.Tests;

[TestFixture]
public class PromotionDalTests : DalTestBase
{
    private IPromotionDal _dal = null!;

    [SetUp]
    public void SetUp() => _dal = new PromotionDal(Db);

    [Test]
    public void Add_NewPromotion_AssignsIdAndSaves()
    {
        var user = NewUser();

        var promotion = _dal.Add(new Promotion
        {
            Name = "promotion-" + Uniq(),
            Description = null,
            StartDate = new DateOnly(2100, 3, 1),
            EndDate = new DateOnly(2100, 3, 8),
            CreatedByUserId = user.UserId
        });

        Assert.Multiple(() =>
        {
            Assert.That(promotion.PromotionId, Is.GreaterThan(0));
            Assert.That(Db.Promotions.AsNoTracking().Any(p => p.PromotionId == promotion.PromotionId), Is.True);
        });
    }

    [Test]
    public void GetById_Existing_ReturnsPromotion()
    {
        var promotion = NewPromotion();

        var found = _dal.GetById(promotion.PromotionId);

        Assert.That(found, Is.Not.Null);
        Assert.That(found!.StartDate, Is.EqualTo(new DateOnly(2100, 1, 1)));
    }

    [Test]
    public void GetById_Missing_ReturnsNull()
    {
        Assert.That(_dal.GetById(-1), Is.Null);
    }

    [Test]
    public void GetAll_ContainsAddedPromotion()
    {
        var promotion = NewPromotion();

        Assert.That(_dal.GetAll().Any(p => p.PromotionId == promotion.PromotionId), Is.True);
    }

    [Test]
    public void GetByPeriod_ReturnsOnlyOverlappingPromotions()
    {
        var promotion = NewPromotion(new DateOnly(2100, 1, 1), new DateOnly(2100, 1, 10));

        var overlapping = _dal.GetByPeriod(new DateOnly(2100, 1, 5), new DateOnly(2100, 1, 20));
        var notOverlapping = _dal.GetByPeriod(new DateOnly(2101, 1, 1), new DateOnly(2101, 1, 5));

        Assert.Multiple(() =>
        {
            Assert.That(overlapping.Any(p => p.PromotionId == promotion.PromotionId), Is.True);
            Assert.That(notOverlapping.Any(p => p.PromotionId == promotion.PromotionId), Is.False);
        });
    }

    [Test]
    public void Update_Existing_ChangesNameAndDates()
    {
        var promotion = NewPromotion();

        var result = _dal.Update(new Promotion
        {
            PromotionId = promotion.PromotionId,
            Name = "changed-" + Uniq(),
            Description = "new description",
            StartDate = new DateOnly(2100, 2, 1),
            EndDate = new DateOnly(2100, 2, 14),
            CreatedByUserId = promotion.CreatedByUserId
        });

        var stored = Db.Promotions.AsNoTracking().Single(p => p.PromotionId == promotion.PromotionId);
        Assert.Multiple(() =>
        {
            Assert.That(result, Is.True);
            Assert.That(stored.Description, Is.EqualTo("new description"));
            Assert.That(stored.EndDate, Is.EqualTo(new DateOnly(2100, 2, 14)));
        });
    }

    [Test]
    public void Update_Missing_ReturnsFalse()
    {
        var user = NewUser();

        var result = _dal.Update(new Promotion
        {
            PromotionId = -1,
            Name = "x",
            StartDate = new DateOnly(2100, 1, 1),
            EndDate = new DateOnly(2100, 1, 2),
            CreatedByUserId = user.UserId
        });

        Assert.That(result, Is.False);
    }

    [Test]
    public void Delete_Existing_RemovesPromotion()
    {
        var promotion = NewPromotion();

        var result = _dal.Delete(promotion.PromotionId);

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.True);
            Assert.That(Db.Promotions.AsNoTracking().Any(p => p.PromotionId == promotion.PromotionId), Is.False);
        });
    }

    [Test]
    public void Delete_Missing_ReturnsFalse()
    {
        Assert.That(_dal.Delete(-1), Is.False);
    }
}
