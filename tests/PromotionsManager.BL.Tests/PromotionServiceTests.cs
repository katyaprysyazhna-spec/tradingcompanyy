using Moq;
using PromotionsManager.BL.Models;
using PromotionsManager.BL.Services;
using PromotionsManager.DAL.Entities;
using PromotionsManager.DAL.Interfaces;

namespace PromotionsManager.BL.Tests;

[TestFixture]
public class PromotionServiceTests
{
    private static readonly DateOnly Today = new(2026, 11, 19);

    private readonly List<Promotion> _promotions = new();
    private readonly List<PromotionProduct> _links = new();
    private readonly List<Product> _products = new();

    private Mock<IPromotionDal> _promotionDal = null!;
    private Mock<IPromotionProductDal> _linkDal = null!;
    private UserSession _session = null!;
    private PromotionService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _promotions.Clear();
        _links.Clear();
        _products.Clear();

        _promotionDal = new Mock<IPromotionDal>();
        _promotionDal.Setup(d => d.GetAll()).Returns(() => _promotions.ToList());
        _promotionDal.Setup(d => d.GetById(It.IsAny<int>()))
            .Returns((int id) => _promotions.FirstOrDefault(p => p.PromotionId == id));
        _promotionDal.Setup(d => d.Add(It.IsAny<Promotion>()))
            .Returns((Promotion p) =>
            {
                p.PromotionId = 100;
                _promotions.Add(p);
                return p;
            });
        _promotionDal.Setup(d => d.Update(It.IsAny<Promotion>())).Returns(true);

        _linkDal = new Mock<IPromotionProductDal>();
        _linkDal.Setup(d => d.GetByPromotion(It.IsAny<int>()))
            .Returns((int id) => _links.Where(l => l.PromotionId == id).ToList());
        _linkDal.Setup(d => d.GetById(It.IsAny<int>(), It.IsAny<int>()))
            .Returns((int pid, int prid) => _links.FirstOrDefault(l => l.PromotionId == pid && l.ProductId == prid));
        _linkDal.Setup(d => d.Add(It.IsAny<PromotionProduct>()))
            .Returns((PromotionProduct l) =>
            {
                _links.Add(l);
                return l;
            });
        _linkDal.Setup(d => d.Delete(It.IsAny<int>(), It.IsAny<int>()))
            .Returns((int pid, int prid) =>
                _links.RemoveAll(l => l.PromotionId == pid && l.ProductId == prid) > 0);

        var productDal = new Mock<IProductDal>();
        productDal.Setup(d => d.GetAll()).Returns(() => _products.ToList());
        productDal.Setup(d => d.GetById(It.IsAny<int>()))
            .Returns((int id) => _products.FirstOrDefault(p => p.ProductId == id));

        var categoryDal = new Mock<ICategoryDal>();
        categoryDal.Setup(d => d.GetAll()).Returns(new List<Category> { new() { CategoryId = 1, Name = "Смартфони" } });

        _session = new UserSession();
        _session.SignIn(new UserInfo(5, "promo", "Ірина Мельник", RoleIds.PromotionManager, "менеджер акцій"));

        var time = new FixedTimeProvider(new DateTimeOffset(2026, 11, 19, 12, 0, 0, TimeSpan.Zero));
        _service = new PromotionService(
            _promotionDal.Object,
            _linkDal.Object,
            productDal.Object,
            categoryDal.Object,
            _session,
            time);

        // акції: минула, активна, дві майбутні
        AddPromotion(1, "Минула", -20, -10);
        AddPromotion(2, "Активна", -2, 5);
        AddPromotion(3, "Майбутня А", 10, 20);
        AddPromotion(4, "Майбутня Б", 30, 40);

        AddProduct(1, "Смартфон", 1000m, false);
        AddProduct(2, "Планшет", 2000m, false);
        AddProduct(3, "Заблокований", 500m, true);
    }

    private void AddPromotion(int id, string name, int startOffset, int endOffset) =>
        _promotions.Add(new Promotion
        {
            PromotionId = id,
            Name = name,
            StartDate = Today.AddDays(startOffset),
            EndDate = Today.AddDays(endOffset),
            CreatedByUserId = 5
        });

    private void AddProduct(int id, string name, decimal price, bool blocked) =>
        _products.Add(new Product
        {
            ProductId = id,
            CategoryId = 1,
            Name = name,
            PurchasePrice = price / 2,
            SalePrice = price,
            IsBlocked = blocked
        });

    // ---------- список і фільтр за статусом ----------

    [Test]
    public void GetPromotions_NoFilter_ReturnsAll() =>
        Assert.That(_service.GetPromotions(), Has.Count.EqualTo(4));

    [TestCase(PromotionStatus.Past, 1)]
    [TestCase(PromotionStatus.Active, 1)]
    [TestCase(PromotionStatus.Future, 2)]
    public void GetPromotions_FilterByStatus_ReturnsOnlyThatStatus(PromotionStatus status, int expected)
    {
        var result = _service.GetPromotions(status);

        Assert.Multiple(() =>
        {
            Assert.That(result, Has.Count.EqualTo(expected));
            Assert.That(result.All(p => p.Status == status), Is.True);
        });
    }

    [Test]
    public void GetPromotions_IsSortedByStartDateDescending()
    {
        var starts = _service.GetPromotions().Select(p => p.StartDate).ToList();

        Assert.That(starts, Is.Ordered.Descending);
    }

    [Test]
    public void GetPromotions_CountsProducts()
    {
        _links.Add(new PromotionProduct { PromotionId = 3, ProductId = 1, DiscountPercent = 10 });
        _links.Add(new PromotionProduct { PromotionId = 3, ProductId = 2, DiscountPercent = 20 });

        Assert.That(_service.GetPromotions().Single(p => p.PromotionId == 3).ProductCount, Is.EqualTo(2));
    }

    // ---------- права доступу ----------

    [Test]
    public void AnyOperation_WithoutLogin_Throws()
    {
        _session.SignOut();

        Assert.Throws<BusinessRuleException>(() => _service.GetPromotions());
    }

    [Test]
    public void AnyOperation_WithOtherRole_Throws()
    {
        _session.SignIn(new UserInfo(1, "admin", "Олена Коваленко", RoleIds.Administrator, "administrator"));

        Assert.Throws<BusinessRuleException>(() =>
            _service.CreatePromotion("Нова", null, Today.AddDays(1), Today.AddDays(2)));
    }

    // ---------- створення ----------

    [Test]
    public void CreatePromotion_Valid_SavesWithCurrentUserAndFutureStatus()
    {
        var created = _service.CreatePromotion("  Нова акція  ", "  опис  ", Today.AddDays(3), Today.AddDays(9));

        Assert.Multiple(() =>
        {
            Assert.That(created.Name, Is.EqualTo("Нова акція"));
            Assert.That(created.Description, Is.EqualTo("опис"));
            Assert.That(created.Status, Is.EqualTo(PromotionStatus.Future));
            Assert.That(_promotions.Single(p => p.PromotionId == 100).CreatedByUserId, Is.EqualTo(5));
        });
    }

    [Test]
    public void CreatePromotion_BlankDescription_StoredAsNull()
    {
        _service.CreatePromotion("Нова", "   ", Today.AddDays(1), Today.AddDays(2));

        Assert.That(_promotions.Single(p => p.PromotionId == 100).Description, Is.Null);
    }

    [TestCase("")]
    [TestCase("   ")]
    public void CreatePromotion_EmptyName_Throws(string name) =>
        Assert.Throws<BusinessRuleException>(() =>
            _service.CreatePromotion(name, null, Today.AddDays(1), Today.AddDays(2)));

    [Test]
    public void CreatePromotion_TooLongName_Throws() =>
        Assert.Throws<BusinessRuleException>(() =>
            _service.CreatePromotion(new string('а', 101), null, Today.AddDays(1), Today.AddDays(2)));

    [Test]
    public void CreatePromotion_EndBeforeStart_Throws() =>
        Assert.Throws<BusinessRuleException>(() =>
            _service.CreatePromotion("Нова", null, Today.AddDays(5), Today.AddDays(2)));

    [Test]
    public void CreatePromotion_StartInPast_Throws() =>
        Assert.Throws<BusinessRuleException>(() =>
            _service.CreatePromotion("Нова", null, Today.AddDays(-1), Today.AddDays(2)));

    [Test]
    public void CreatePromotion_Invalid_DoesNotCallDal()
    {
        Assert.Throws<BusinessRuleException>(() =>
            _service.CreatePromotion("", null, Today.AddDays(1), Today.AddDays(2)));

        _promotionDal.Verify(d => d.Add(It.IsAny<Promotion>()), Times.Never);
    }

    // ---------- редагування лише майбутньої акції ----------

    [Test]
    public void UpdatePromotion_Future_Succeeds()
    {
        var updated = _service.UpdatePromotion(3, "Нова назва", "опис", Today.AddDays(12), Today.AddDays(22));

        Assert.Multiple(() =>
        {
            Assert.That(updated.Name, Is.EqualTo("Нова назва"));
            Assert.That(updated.StartDate, Is.EqualTo(Today.AddDays(12)));
        });
        _promotionDal.Verify(d => d.Update(It.Is<Promotion>(p => p.PromotionId == 3 && p.Name == "Нова назва")), Times.Once);
    }

    [TestCase(1)] // минула
    [TestCase(2)] // активна
    public void UpdatePromotion_NotFuture_Throws(int promotionId)
    {
        var ex = Assert.Throws<BusinessRuleException>(() =>
            _service.UpdatePromotion(promotionId, "Нова назва", null, Today.AddDays(5), Today.AddDays(9)));

        Assert.That(ex!.Message, Does.Contain("майбутню"));
        _promotionDal.Verify(d => d.Update(It.IsAny<Promotion>()), Times.Never);
    }

    [Test]
    public void UpdatePromotion_Missing_Throws() =>
        Assert.Throws<BusinessRuleException>(() =>
            _service.UpdatePromotion(999, "Назва", null, Today.AddDays(5), Today.AddDays(9)));

    [Test]
    public void UpdatePromotion_KeepsOriginalAuthor()
    {
        _promotions.Single(p => p.PromotionId == 3).CreatedByUserId = 42;

        _service.UpdatePromotion(3, "Назва", null, Today.AddDays(5), Today.AddDays(9));

        _promotionDal.Verify(d => d.Update(It.Is<Promotion>(p => p.CreatedByUserId == 42)), Times.Once);
    }

    // ---------- товари в акції ----------

    [Test]
    public void AddProduct_ToFuturePromotion_Saves()
    {
        _service.AddProduct(3, 1, 15.555m);

        var link = _links.Single();
        Assert.Multiple(() =>
        {
            Assert.That(link.PromotionId, Is.EqualTo(3));
            Assert.That(link.ProductId, Is.EqualTo(1));
            Assert.That(link.DiscountPercent, Is.EqualTo(15.56m));
        });
    }

    [TestCase(0)]
    [TestCase(-5)]
    [TestCase(90.01)]
    [TestCase(100)]
    public void AddProduct_DiscountOutOfRange_Throws(double discount)
    {
        Assert.Throws<BusinessRuleException>(() => _service.AddProduct(3, 1, (decimal)discount));
        Assert.That(_links, Is.Empty);
    }

    [Test]
    public void AddProduct_MaxDiscount_IsAllowed()
    {
        _service.AddProduct(3, 1, 90m);

        Assert.That(_links, Has.Count.EqualTo(1));
    }

    [Test]
    public void AddProduct_Duplicate_Throws()
    {
        _service.AddProduct(3, 1, 10m);

        Assert.Throws<BusinessRuleException>(() => _service.AddProduct(3, 1, 20m));
        Assert.That(_links, Has.Count.EqualTo(1));
    }

    [Test]
    public void AddProduct_BlockedProduct_Throws()
    {
        Assert.Throws<BusinessRuleException>(() => _service.AddProduct(3, 3, 10m));
        Assert.That(_links, Is.Empty);
    }

    [Test]
    public void AddProduct_UnknownProduct_Throws() =>
        Assert.Throws<BusinessRuleException>(() => _service.AddProduct(3, 999, 10m));

    [TestCase(1)]
    [TestCase(2)]
    public void AddProduct_ToPastOrActivePromotion_Throws(int promotionId)
    {
        Assert.Throws<BusinessRuleException>(() => _service.AddProduct(promotionId, 1, 10m));
        Assert.That(_links, Is.Empty);
    }

    [Test]
    public void GetAvailableProducts_ExcludesBlockedAndAlreadyAdded()
    {
        _service.AddProduct(3, 1, 10m);

        var available = _service.GetAvailableProducts(3);

        Assert.That(available.Select(p => p.ProductId), Is.EqualTo(new[] { 2 }));
    }

    [Test]
    public void GetPromotionProducts_ReturnsDiscountedPrices()
    {
        _service.AddProduct(3, 1, 25m);

        var item = _service.GetPromotionProducts(3).Single();

        Assert.Multiple(() =>
        {
            Assert.That(item.ProductName, Is.EqualTo("Смартфон"));
            Assert.That(item.DiscountedPrice, Is.EqualTo(750m));
        });
    }

    [Test]
    public void RemoveProduct_FuturePromotion_RemovesLink()
    {
        _service.AddProduct(3, 1, 10m);

        _service.RemoveProduct(3, 1);

        Assert.That(_links, Is.Empty);
    }

    [Test]
    public void RemoveProduct_ActivePromotion_Throws()
    {
        _links.Add(new PromotionProduct { PromotionId = 2, ProductId = 1, DiscountPercent = 10 });

        Assert.Throws<BusinessRuleException>(() => _service.RemoveProduct(2, 1));
        Assert.That(_links, Has.Count.EqualTo(1));
    }

    [Test]
    public void RemoveProduct_NotInPromotion_Throws() =>
        Assert.Throws<BusinessRuleException>(() => _service.RemoveProduct(3, 1));
}
