using AutoMapper;
using PromotionsManager.BL;
using PromotionsManager.BL.Models;
using PromotionsManager.Mvc.Infrastructure;
using PromotionsManager.Mvc.Models;

namespace PromotionsManager.Mvc.Tests;

[TestFixture]
public class MappingProfileTests
{
    private MapperConfiguration _configuration = null!;
    private IMapper _mapper = null!;

    [SetUp]
    public void SetUp()
    {
        _configuration = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = _configuration.CreateMapper();
    }

    [Test]
    public void Configuration_IsValid() => _configuration.AssertConfigurationIsValid();

    [TestCase(PromotionStatus.Past, "Минула", "status-past", false)]
    [TestCase(PromotionStatus.Active, "Активна", "status-active", false)]
    [TestCase(PromotionStatus.Future, "Майбутня", "status-future", true)]
    public void PromotionInfo_MapsToListItem(PromotionStatus status, string text, string css, bool canEdit)
    {
        var info = new PromotionInfo(4, "Акція", "Опис", new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 9), status, 2);

        var item = _mapper.Map<PromotionListItemViewModel>(info);

        Assert.Multiple(() =>
        {
            Assert.That(item.PromotionId, Is.EqualTo(4));
            Assert.That(item.Name, Is.EqualTo("Акція"));
            Assert.That(item.StartDate, Is.EqualTo(new DateOnly(2026, 12, 1)));
            Assert.That(item.ProductCount, Is.EqualTo(2));
            Assert.That(item.StatusText, Is.EqualTo(text));
            Assert.That(item.StatusCss, Is.EqualTo(css));
            Assert.That(item.CanEdit, Is.EqualTo(canEdit));
        });
    }

    [Test]
    public void PromotionInfo_MapsToEditForm()
    {
        var info = new PromotionInfo(4, "Акція", null, new DateOnly(2026, 12, 20), new DateOnly(2026, 12, 25), PromotionStatus.Future, 0);

        var form = _mapper.Map<PromotionFormViewModel>(info);

        Assert.Multiple(() =>
        {
            Assert.That(form.PromotionId, Is.EqualTo(4));
            Assert.That(form.Name, Is.EqualTo("Акція"));
            Assert.That(form.StartDate, Is.EqualTo(new DateOnly(2026, 12, 20)));
            Assert.That(form.EndDate, Is.EqualTo(new DateOnly(2026, 12, 25)));
            Assert.That(form.IsEdit, Is.True);
        });
    }

    [Test]
    public void PromotionProductInfo_MapsWithDiscountedPrice()
    {
        var info = new PromotionProductInfo(10, "Молоко", 40m, 25m);

        var vm = _mapper.Map<PromotionProductViewModel>(info);

        Assert.Multiple(() =>
        {
            Assert.That(vm.ProductName, Is.EqualTo("Молоко"));
            Assert.That(vm.DiscountPercent, Is.EqualTo(25m));
            Assert.That(vm.DiscountedPrice, Is.EqualTo(30m));
        });
    }

    [Test]
    public void ProductInfo_MapsToOption()
    {
        var vm = _mapper.Map<ProductOptionViewModel>(new ProductInfo(11, "Хліб", "Випічка", 30m));

        Assert.Multiple(() =>
        {
            Assert.That(vm.ProductId, Is.EqualTo(11));
            Assert.That(vm.DisplayName, Does.StartWith("Хліб (Випічка)"));
        });
    }
}
