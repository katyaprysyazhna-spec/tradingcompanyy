using System.Reflection;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using PromotionsManager.BL;
using PromotionsManager.BL.Models;
using PromotionsManager.BL.Services;
using PromotionsManager.Mvc.Controllers;
using PromotionsManager.Mvc.Infrastructure;
using PromotionsManager.Mvc.Models;

namespace PromotionsManager.Mvc.Tests;

[TestFixture]
public class PromotionsControllerTests
{
    private Mock<IPromotionService> _service = null!;
    private PromotionsController _controller = null!;

    private static readonly PromotionInfo Past = new(
        1, "Осінь", null, new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 10), PromotionStatus.Past, 3);

    private static readonly PromotionInfo Active = new(
        2, "Чорна п'ятниця", "Великі знижки", new DateOnly(2026, 11, 25), new DateOnly(2026, 12, 10), PromotionStatus.Active, 5);

    private static readonly PromotionInfo Future = new(
        3, "Новий рік", "Святкові товари", new DateOnly(2026, 12, 20), new DateOnly(2027, 1, 5), PromotionStatus.Future, 0);

    [SetUp]
    public void SetUp()
    {
        _service = new Mock<IPromotionService>();

        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>()).CreateMapper();
        var time = new FixedTimeProvider(new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero));

        _controller = new PromotionsController(_service.Object, mapper, time)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>())
        };
    }

    private static string ModelError(Controller controller) =>
        controller.ModelState[string.Empty]!.Errors[0].ErrorMessage;

    private static PromotionFormViewModel ValidForm(int id = 0) => new()
    {
        PromotionId = id,
        Name = "Нова акція",
        Description = "Опис",
        StartDate = new DateOnly(2026, 12, 20),
        EndDate = new DateOnly(2026, 12, 31)
    };

    // ---------- авторизація ----------

    [Test]
    public void Controller_RequiresPromotionManagerPolicy()
    {
        var attribute = typeof(PromotionsController).GetCustomAttribute<AuthorizeAttribute>();

        Assert.That(attribute, Is.Not.Null);
        Assert.That(attribute!.Policy, Is.EqualTo(AuthorizationPolicies.PromotionManager));
    }

    // ---------- список і фільтр ----------

    [Test]
    public void Index_NoFilter_ReturnsAllPromotionsMapped()
    {
        IReadOnlyList<PromotionInfo> all = new[] { Active, Past };
        _service.Setup(s => s.GetPromotions(null)).Returns(all);

        var result = _controller.Index(null) as ViewResult;
        var model = result!.Model as PromotionsIndexViewModel;

        Assert.Multiple(() =>
        {
            Assert.That(model!.Status, Is.Null);
            Assert.That(model.Items, Has.Count.EqualTo(2));
            Assert.That(model.Items[0].Name, Is.EqualTo("Чорна п'ятниця"));
            Assert.That(model.Items[0].StatusText, Is.EqualTo("Активна"));
            Assert.That(model.Items[1].StatusText, Is.EqualTo("Минула"));
        });
    }

    [Test]
    public void Index_WithStatusFilter_PassesFilterToService()
    {
        IReadOnlyList<PromotionInfo> future = new[] { Future };
        _service.Setup(s => s.GetPromotions(PromotionStatus.Future)).Returns(future);

        var result = _controller.Index(PromotionStatus.Future) as ViewResult;
        var model = result!.Model as PromotionsIndexViewModel;

        Assert.Multiple(() =>
        {
            Assert.That(model!.Status, Is.EqualTo(PromotionStatus.Future));
            Assert.That(model.Items, Has.Count.EqualTo(1));
            Assert.That(model.Items[0].CanEdit, Is.True);
        });
        _service.Verify(s => s.GetPromotions(PromotionStatus.Future), Times.Once);
    }

    // ---------- створення ----------

    [Test]
    public void Create_Get_SuggestsDatesStartingToday()
    {
        var result = _controller.Create() as ViewResult;
        var model = result!.Model as PromotionFormViewModel;

        Assert.Multiple(() =>
        {
            Assert.That(model!.StartDate, Is.EqualTo(new DateOnly(2026, 12, 1)));
            Assert.That(model.EndDate, Is.EqualTo(new DateOnly(2026, 12, 8)));
        });
    }

    [Test]
    public void Create_Post_InvalidModel_ReturnsViewWithoutCallingService()
    {
        _controller.ModelState.AddModelError("Name", "Вкажіть назву акції.");
        var form = ValidForm();

        var result = _controller.Create(form);

        Assert.That(result, Is.TypeOf<ViewResult>());
        _service.Verify(s => s.CreatePromotion(
            It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<DateOnly>(), It.IsAny<DateOnly>()), Times.Never);
    }

    [Test]
    public void Create_Post_Valid_CreatesAndRedirectsToProducts()
    {
        var form = ValidForm();
        _service.Setup(s => s.CreatePromotion(form.Name, form.Description, form.StartDate!.Value, form.EndDate!.Value))
            .Returns(Future with { PromotionId = 7, Name = form.Name });

        var result = _controller.Create(form) as RedirectToActionResult;

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo(nameof(PromotionsController.Products)));
            Assert.That(result.RouteValues!["id"], Is.EqualTo(7));
            Assert.That(_controller.TempData["Success"], Is.Not.Null);
        });
    }

    [Test]
    public void Create_Post_BusinessRuleViolation_ShowsMessageInForm()
    {
        _service.Setup(s => s.CreatePromotion(
                It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<DateOnly>(), It.IsAny<DateOnly>()))
            .Throws(new BusinessRuleException("Дата початку не може бути в минулому."));

        var result = _controller.Create(ValidForm());

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.TypeOf<ViewResult>());
            Assert.That(_controller.ModelState.IsValid, Is.False);
            Assert.That(ModelError(_controller), Is.EqualTo("Дата початку не може бути в минулому."));
        });
    }

    // ---------- редагування ----------

    [Test]
    public void Edit_Get_FuturePromotion_ReturnsFilledForm()
    {
        _service.Setup(s => s.GetPromotion(3)).Returns(Future);

        var result = _controller.Edit(3) as ViewResult;
        var model = result!.Model as PromotionFormViewModel;

        Assert.Multiple(() =>
        {
            Assert.That(model!.PromotionId, Is.EqualTo(3));
            Assert.That(model.Name, Is.EqualTo("Новий рік"));
            Assert.That(model.StartDate, Is.EqualTo(new DateOnly(2026, 12, 20)));
            Assert.That(model.IsEdit, Is.True);
        });
    }

    [TestCase(PromotionStatus.Past)]
    [TestCase(PromotionStatus.Active)]
    public void Edit_Get_NotFuturePromotion_RedirectsWithError(PromotionStatus status)
    {
        var promotion = status == PromotionStatus.Past ? Past : Active;
        _service.Setup(s => s.GetPromotion(promotion.PromotionId)).Returns(promotion);

        var result = _controller.Edit(promotion.PromotionId) as RedirectToActionResult;

        Assert.Multiple(() =>
        {
            Assert.That(result!.ActionName, Is.EqualTo(nameof(PromotionsController.Index)));
            Assert.That(_controller.TempData["Error"], Is.Not.Null);
        });
    }

    [Test]
    public void Edit_Get_PromotionNotFound_RedirectsWithError()
    {
        _service.Setup(s => s.GetPromotion(99)).Throws(new BusinessRuleException("Акцію не знайдено."));

        var result = _controller.Edit(99) as RedirectToActionResult;

        Assert.Multiple(() =>
        {
            Assert.That(result!.ActionName, Is.EqualTo(nameof(PromotionsController.Index)));
            Assert.That(_controller.TempData["Error"], Is.EqualTo("Акцію не знайдено."));
        });
    }

    [Test]
    public void Edit_Post_Valid_UpdatesAndRedirectsToList()
    {
        var form = ValidForm();
        _service.Setup(s => s.UpdatePromotion(3, form.Name, form.Description, form.StartDate!.Value, form.EndDate!.Value))
            .Returns(Future with { Name = form.Name });

        var result = _controller.Edit(3, form) as RedirectToActionResult;

        Assert.Multiple(() =>
        {
            Assert.That(result!.ActionName, Is.EqualTo(nameof(PromotionsController.Index)));
            Assert.That(form.PromotionId, Is.EqualTo(3));
        });
        _service.Verify(s => s.UpdatePromotion(
            3, form.Name, form.Description, form.StartDate!.Value, form.EndDate!.Value), Times.Once);
    }

    [Test]
    public void Edit_Post_InvalidModel_ReturnsViewWithoutCallingService()
    {
        _controller.ModelState.AddModelError("EndDate", "Помилка");

        var result = _controller.Edit(3, ValidForm());

        Assert.That(result, Is.TypeOf<ViewResult>());
        _service.Verify(s => s.UpdatePromotion(
            It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<DateOnly>(), It.IsAny<DateOnly>()), Times.Never);
    }

    [Test]
    public void Edit_Post_ServiceRejectsNotFuture_ShowsMessage()
    {
        _service.Setup(s => s.UpdatePromotion(
                It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<DateOnly>(), It.IsAny<DateOnly>()))
            .Throws(new BusinessRuleException("Редагувати можна лише майбутню акцію."));

        var result = _controller.Edit(2, ValidForm());

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.TypeOf<ViewResult>());
            Assert.That(ModelError(_controller), Does.Contain("майбутню"));
        });
    }

    // ---------- товари акції ----------

    [Test]
    public void Products_Get_FuturePromotion_LoadsProductsAndAvailableList()
    {
        _service.Setup(s => s.GetPromotion(3)).Returns(Future);
        IReadOnlyList<PromotionProductInfo> inPromotion = new[] { new PromotionProductInfo(10, "Молоко", 40m, 25m) };
        IReadOnlyList<ProductInfo> available = new[] { new ProductInfo(11, "Хліб", "Випічка", 30m) };
        _service.Setup(s => s.GetPromotionProducts(3)).Returns(inPromotion);
        _service.Setup(s => s.GetAvailableProducts(3)).Returns(available);

        var result = _controller.Products(3) as ViewResult;
        var model = result!.Model as PromotionProductsPageViewModel;

        Assert.Multiple(() =>
        {
            Assert.That(model!.Promotion.CanEdit, Is.True);
            Assert.That(model.Products, Has.Count.EqualTo(1));
            Assert.That(model.Products[0].DiscountedPrice, Is.EqualTo(30m));
            Assert.That(model.AvailableProducts, Has.Count.EqualTo(1));
            Assert.That(model.AvailableProducts[0].ProductId, Is.EqualTo(11));
        });
    }

    [Test]
    public void Products_Get_ActivePromotion_DoesNotOfferProductsToAdd()
    {
        _service.Setup(s => s.GetPromotion(2)).Returns(Active);
        IReadOnlyList<PromotionProductInfo> none = Array.Empty<PromotionProductInfo>();
        _service.Setup(s => s.GetPromotionProducts(2)).Returns(none);

        var result = _controller.Products(2) as ViewResult;
        var model = result!.Model as PromotionProductsPageViewModel;

        Assert.Multiple(() =>
        {
            Assert.That(model!.Promotion.CanEdit, Is.False);
            Assert.That(model.AvailableProducts, Is.Empty);
        });
        _service.Verify(s => s.GetAvailableProducts(It.IsAny<int>()), Times.Never);
    }

    [Test]
    public void Products_Get_PromotionNotFound_RedirectsToList()
    {
        _service.Setup(s => s.GetPromotion(99)).Throws(new BusinessRuleException("Акцію не знайдено."));

        var result = _controller.Products(99) as RedirectToActionResult;

        Assert.That(result!.ActionName, Is.EqualTo(nameof(PromotionsController.Index)));
    }

    [Test]
    public void AddProduct_Valid_AddsAndRedirectsBack()
    {
        var form = new AddProductViewModel { ProductId = 5, DiscountPercent = 15m };

        var result = _controller.AddProduct(3, form) as RedirectToActionResult;

        Assert.Multiple(() =>
        {
            Assert.That(result!.ActionName, Is.EqualTo(nameof(PromotionsController.Products)));
            Assert.That(result.RouteValues!["id"], Is.EqualTo(3));
        });
        _service.Verify(s => s.AddProduct(3, 5, 15m), Times.Once);
    }

    [Test]
    public void AddProduct_InvalidModel_ReturnsProductsViewWithoutCallingService()
    {
        _service.Setup(s => s.GetPromotion(3)).Returns(Future);
        IReadOnlyList<PromotionProductInfo> none = Array.Empty<PromotionProductInfo>();
        IReadOnlyList<ProductInfo> available = Array.Empty<ProductInfo>();
        _service.Setup(s => s.GetPromotionProducts(3)).Returns(none);
        _service.Setup(s => s.GetAvailableProducts(3)).Returns(available);
        _controller.ModelState.AddModelError("DiscountPercent", "Вкажіть знижку.");

        var result = _controller.AddProduct(3, new AddProductViewModel { ProductId = 5 }) as ViewResult;

        Assert.Multiple(() =>
        {
            Assert.That(result!.ViewName, Is.EqualTo(nameof(PromotionsController.Products)));
            Assert.That(result.Model, Is.TypeOf<PromotionProductsPageViewModel>());
        });
        _service.Verify(s => s.AddProduct(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<decimal>()), Times.Never);
    }

    [Test]
    public void AddProduct_ServiceRejects_ShowsMessageOnProductsPage()
    {
        _service.Setup(s => s.GetPromotion(3)).Returns(Future);
        IReadOnlyList<PromotionProductInfo> none = Array.Empty<PromotionProductInfo>();
        IReadOnlyList<ProductInfo> available = Array.Empty<ProductInfo>();
        _service.Setup(s => s.GetPromotionProducts(3)).Returns(none);
        _service.Setup(s => s.GetAvailableProducts(3)).Returns(available);
        _service.Setup(s => s.AddProduct(3, 5, 95m))
            .Throws(new BusinessRuleException("Знижка має бути більшою за 0 і не більшою за 90 %."));

        var result = _controller.AddProduct(3, new AddProductViewModel { ProductId = 5, DiscountPercent = 95m }) as ViewResult;

        Assert.Multiple(() =>
        {
            Assert.That(result!.ViewName, Is.EqualTo(nameof(PromotionsController.Products)));
            Assert.That(ModelError(_controller), Does.Contain("90"));
        });
    }

    [Test]
    public void RemoveProduct_CallsServiceAndRedirectsBack()
    {
        var result = _controller.RemoveProduct(3, 5) as RedirectToActionResult;

        Assert.That(result!.ActionName, Is.EqualTo(nameof(PromotionsController.Products)));
        _service.Verify(s => s.RemoveProduct(3, 5), Times.Once);
    }

    [Test]
    public void RemoveProduct_ServiceRejects_PutsErrorInTempData()
    {
        _service.Setup(s => s.RemoveProduct(2, 5)).Throws(new BusinessRuleException("Склад змінювати не можна."));

        var result = _controller.RemoveProduct(2, 5);

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.TypeOf<RedirectToActionResult>());
            Assert.That(_controller.TempData["Error"], Is.EqualTo("Склад змінювати не можна."));
        });
    }
}
