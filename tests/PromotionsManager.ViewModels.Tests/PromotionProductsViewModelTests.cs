using Moq;
using PromotionsManager.BL;
using PromotionsManager.BL.Models;
using PromotionsManager.BL.Services;

namespace PromotionsManager.ViewModels.Tests;

[TestFixture]
public class PromotionProductsViewModelTests
{
    private static readonly DateOnly Today = new(2026, 11, 19);

    private Mock<IPromotionService> _service = null!;
    private Mock<INavigationService> _navigation = null!;
    private Mock<IDialogService> _dialogs = null!;
    private PromotionProductsViewModel _viewModel = null!;

    [SetUp]
    public void SetUp()
    {
        _service = new Mock<IPromotionService>();
        _navigation = new Mock<INavigationService>();
        _dialogs = new Mock<IDialogService>();

        _service.Setup(s => s.GetPromotionProducts(It.IsAny<int>()))
            .Returns(new List<PromotionProductInfo> { new(1, "Смартфон", 1000m, 10m) });
        _service.Setup(s => s.GetAvailableProducts(It.IsAny<int>()))
            .Returns(new List<ProductInfo> { new(2, "Планшет", "Планшети", 2000m) });

        _viewModel = new PromotionProductsViewModel(_service.Object, _navigation.Object, _dialogs.Object);
    }

    private static PromotionInfo Promotion(PromotionStatus status) =>
        new(3, "Акція", null, Today.AddDays(5), Today.AddDays(9), status, 1);

    [TestCase("10", 10)]
    [TestCase("12,5", 12.5)]
    [TestCase("12.5", 12.5)]
    [TestCase("  7 ", 7)]
    public void TryParseDiscount_AcceptsCommaAndDot(string text, double expected)
    {
        Assert.Multiple(() =>
        {
            Assert.That(PromotionProductsViewModel.TryParseDiscount(text, out var value), Is.True);
            Assert.That(value, Is.EqualTo((decimal)expected));
        });
    }

    [TestCase("")]
    [TestCase("abc")]
    [TestCase("1,2,3")]
    public void TryParseDiscount_RejectsGarbage(string text) =>
        Assert.That(PromotionProductsViewModel.TryParseDiscount(text, out _), Is.False);

    [Test]
    public void Initialize_LoadsItemsAndAvailableProducts()
    {
        _viewModel.Initialize(Promotion(PromotionStatus.Future));

        Assert.Multiple(() =>
        {
            Assert.That(_viewModel.Items, Has.Count.EqualTo(1));
            Assert.That(_viewModel.AvailableProducts, Has.Count.EqualTo(1));
            Assert.That(_viewModel.CanEdit, Is.True);
        });
    }

    [Test]
    public void AddCommand_RequiresSelectedProduct()
    {
        _viewModel.Initialize(Promotion(PromotionStatus.Future));
        Assert.That(_viewModel.AddCommand.CanExecute(null), Is.False);

        _viewModel.SelectedAvailable = _viewModel.AvailableProducts[0];

        Assert.That(_viewModel.AddCommand.CanExecute(null), Is.True);
    }

    [TestCase(PromotionStatus.Past)]
    [TestCase(PromotionStatus.Active)]
    public void NotFuturePromotion_CannotBeChanged(PromotionStatus status)
    {
        _viewModel.Initialize(Promotion(status));
        _viewModel.SelectedAvailable = _viewModel.AvailableProducts[0];
        _viewModel.SelectedItem = _viewModel.Items[0];

        Assert.Multiple(() =>
        {
            Assert.That(_viewModel.CanEdit, Is.False);
            Assert.That(_viewModel.AddCommand.CanExecute(null), Is.False);
            Assert.That(_viewModel.RemoveCommand.CanExecute(null), Is.False);
        });
    }

    [Test]
    public void Add_ValidDiscount_CallsService()
    {
        _viewModel.Initialize(Promotion(PromotionStatus.Future));
        _viewModel.SelectedAvailable = _viewModel.AvailableProducts[0];
        _viewModel.DiscountText = "15,5";

        _viewModel.AddCommand.Execute(null);

        _service.Verify(s => s.AddProduct(3, 2, 15.5m), Times.Once);
    }

    [TestCase("0")]
    [TestCase("91")]
    [TestCase("abc")]
    [TestCase("")]
    public void Add_InvalidDiscount_DoesNotCallService(string text)
    {
        _viewModel.Initialize(Promotion(PromotionStatus.Future));
        _viewModel.SelectedAvailable = _viewModel.AvailableProducts[0];
        _viewModel.DiscountText = text;

        _viewModel.AddCommand.Execute(null);

        Assert.That(_viewModel.HasErrors, Is.True);
        _service.Verify(s => s.AddProduct(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<decimal>()), Times.Never);
    }

    [Test]
    public void Add_ServiceRejects_ShowsError()
    {
        _service.Setup(s => s.AddProduct(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<decimal>()))
            .Throws(new BusinessRuleException("Цей товар уже є в акції."));
        _viewModel.Initialize(Promotion(PromotionStatus.Future));
        _viewModel.SelectedAvailable = _viewModel.AvailableProducts[0];

        _viewModel.AddCommand.Execute(null);

        _dialogs.Verify(d => d.ShowError("Цей товар уже є в акції."), Times.Once);
    }

    [Test]
    public void Remove_Confirmed_CallsService()
    {
        _dialogs.Setup(d => d.Confirm(It.IsAny<string>())).Returns(true);
        _viewModel.Initialize(Promotion(PromotionStatus.Future));
        _viewModel.SelectedItem = _viewModel.Items[0];

        _viewModel.RemoveCommand.Execute(null);

        _service.Verify(s => s.RemoveProduct(3, 1), Times.Once);
    }

    [Test]
    public void Remove_Declined_DoesNothing()
    {
        _dialogs.Setup(d => d.Confirm(It.IsAny<string>())).Returns(false);
        _viewModel.Initialize(Promotion(PromotionStatus.Future));
        _viewModel.SelectedItem = _viewModel.Items[0];

        _viewModel.RemoveCommand.Execute(null);

        _service.Verify(s => s.RemoveProduct(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }
}
