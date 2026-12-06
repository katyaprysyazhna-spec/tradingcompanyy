using Moq;
using PromotionsManager.BL;
using PromotionsManager.BL.Models;
using PromotionsManager.BL.Services;

namespace PromotionsManager.ViewModels.Tests;

[TestFixture]
public class PromotionEditViewModelTests
{
    private static readonly DateOnly Today = new(2026, 11, 19);

    private Mock<IPromotionService> _service = null!;
    private Mock<INavigationService> _navigation = null!;
    private Mock<IDialogService> _dialogs = null!;
    private PromotionEditViewModel _viewModel = null!;

    [SetUp]
    public void SetUp()
    {
        _service = new Mock<IPromotionService>();
        _navigation = new Mock<INavigationService>();
        _dialogs = new Mock<IDialogService>();
        var time = new FixedTimeProvider(new DateTimeOffset(2026, 11, 19, 12, 0, 0, TimeSpan.Zero));
        _viewModel = new PromotionEditViewModel(_service.Object, _navigation.Object, _dialogs.Object, time);
    }

    private static IEnumerable<string> Errors(PromotionEditViewModel vm, string property) =>
        vm.GetErrors(property).Cast<string>();

    [Test]
    public void NewPromotion_HasFutureDefaultDates()
    {
        Assert.Multiple(() =>
        {
            Assert.That(_viewModel.Title, Is.EqualTo("Нова акція"));
            Assert.That(_viewModel.StartDate, Is.EqualTo(new DateTime(2026, 11, 20)));
            Assert.That(_viewModel.EndDate, Is.GreaterThan(_viewModel.StartDate));
        });
    }

    [Test]
    public void Name_Empty_IsInvalid()
    {
        _viewModel.Name = "x";
        _viewModel.Name = "";

        Assert.That(Errors(_viewModel, nameof(PromotionEditViewModel.Name)), Is.Not.Empty);
    }

    [Test]
    public void Name_TooLong_IsInvalid()
    {
        _viewModel.Name = new string('а', 101);

        Assert.That(Errors(_viewModel, nameof(PromotionEditViewModel.Name)), Is.Not.Empty);
    }

    [Test]
    public void EndDate_BeforeStart_IsInvalid()
    {
        _viewModel.StartDate = new DateTime(2026, 12, 10);
        _viewModel.EndDate = new DateTime(2026, 12, 1);

        Assert.That(Errors(_viewModel, nameof(PromotionEditViewModel.EndDate)), Is.Not.Empty);
    }

    [Test]
    public void ChangingStart_RevalidatesEnd()
    {
        _viewModel.StartDate = new DateTime(2026, 12, 1);
        _viewModel.EndDate = new DateTime(2026, 12, 5);
        Assert.That(Errors(_viewModel, nameof(PromotionEditViewModel.EndDate)), Is.Empty);

        _viewModel.StartDate = new DateTime(2026, 12, 20);

        Assert.That(Errors(_viewModel, nameof(PromotionEditViewModel.EndDate)), Is.Not.Empty);
    }

    [Test]
    public void StartDate_InPast_IsInvalid()
    {
        _viewModel.StartDate = new DateTime(2026, 11, 1);

        Assert.That(Errors(_viewModel, nameof(PromotionEditViewModel.StartDate)), Is.Not.Empty);
    }

    [Test]
    public void StartDate_Today_IsValid()
    {
        _viewModel.StartDate = new DateTime(2026, 11, 19);

        Assert.That(Errors(_viewModel, nameof(PromotionEditViewModel.StartDate)), Is.Empty);
    }

    [Test]
    public void Save_Invalid_DoesNotCallService()
    {
        _viewModel.Name = "";

        _viewModel.SaveCommand.Execute(null);

        _service.Verify(s => s.CreatePromotion(It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<DateOnly>(), It.IsAny<DateOnly>()), Times.Never);
        Assert.That(_viewModel.HasErrors, Is.True);
    }

    [Test]
    public void Save_New_CallsCreateAndGoesBack()
    {
        _viewModel.Name = "Зимовий розпродаж";
        _viewModel.Description = "знижки";
        _viewModel.StartDate = new DateTime(2026, 12, 1);
        _viewModel.EndDate = new DateTime(2026, 12, 10);

        _viewModel.SaveCommand.Execute(null);

        _service.Verify(s => s.CreatePromotion("Зимовий розпродаж", "знижки", new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 10)), Times.Once);
        _navigation.Verify(n => n.NavigateTo<PromotionsListViewModel>(), Times.Once);
    }

    [Test]
    public void Save_Existing_CallsUpdate()
    {
        var promotion = new PromotionInfo(7, "Стара", "опис", Today.AddDays(10), Today.AddDays(15), PromotionStatus.Future, 0);
        _viewModel.Initialize(promotion);
        _viewModel.Name = "Нова назва";

        _viewModel.SaveCommand.Execute(null);

        Assert.That(_viewModel.Title, Is.EqualTo("Редагування акції"));
        _service.Verify(s => s.UpdatePromotion(7, "Нова назва", "опис", Today.AddDays(10), Today.AddDays(15)), Times.Once);
    }

    [Test]
    public void Save_BusinessRuleViolation_ShowsErrorAndStays()
    {
        _service.Setup(s => s.CreatePromotion(It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<DateOnly>(), It.IsAny<DateOnly>()))
            .Throws(new BusinessRuleException("помилка правила"));
        _viewModel.Name = "Акція";

        _viewModel.SaveCommand.Execute(null);

        _dialogs.Verify(d => d.ShowError("помилка правила"), Times.Once);
        _navigation.Verify(n => n.NavigateTo<PromotionsListViewModel>(), Times.Never);
    }
}
