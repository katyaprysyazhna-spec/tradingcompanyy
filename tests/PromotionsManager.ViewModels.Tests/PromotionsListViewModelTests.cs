using Moq;
using PromotionsManager.BL;
using PromotionsManager.BL.Models;
using PromotionsManager.BL.Services;

namespace PromotionsManager.ViewModels.Tests;

[TestFixture]
public class PromotionsListViewModelTests
{
    private static readonly DateOnly Today = new(2026, 11, 19);

    private Mock<IPromotionService> _service = null!;
    private Mock<INavigationService> _navigation = null!;
    private Mock<IDialogService> _dialogs = null!;

    private static PromotionInfo Make(int id, PromotionStatus status) =>
        new(id, $"Акція {id}", null, Today, Today.AddDays(3), status, 0);

    [SetUp]
    public void SetUp()
    {
        _service = new Mock<IPromotionService>();
        _navigation = new Mock<INavigationService>();
        _dialogs = new Mock<IDialogService>();

        _service.Setup(s => s.GetPromotions(null)).Returns(new List<PromotionInfo>
        {
            Make(1, PromotionStatus.Past),
            Make(2, PromotionStatus.Active),
            Make(3, PromotionStatus.Future)
        });
        _service.Setup(s => s.GetPromotions(PromotionStatus.Future)).Returns(new List<PromotionInfo>
        {
            Make(3, PromotionStatus.Future)
        });
    }

    private PromotionsListViewModel Create() =>
        new(_service.Object, _navigation.Object, _dialogs.Object);

    [Test]
    public void Constructor_LoadsAllPromotions() =>
        Assert.That(Create().Items, Has.Count.EqualTo(3));

    [Test]
    public void ChangingFilter_ReloadsWithThatStatus()
    {
        var viewModel = Create();

        viewModel.SelectedFilter = viewModel.FilterOptions.Single(f => f.Status == PromotionStatus.Future);

        Assert.Multiple(() =>
        {
            Assert.That(viewModel.Items, Has.Count.EqualTo(1));
            Assert.That(viewModel.Items[0].PromotionId, Is.EqualTo(3));
        });
        _service.Verify(s => s.GetPromotions(PromotionStatus.Future), Times.Once);
    }

    [Test]
    public void FilterOptions_ContainAllStatuses()
    {
        var statuses = Create().FilterOptions.Select(f => f.Status).ToList();

        Assert.That(statuses, Is.EquivalentTo(new PromotionStatus?[]
        {
            null, PromotionStatus.Past, PromotionStatus.Active, PromotionStatus.Future
        }));
    }

    [TestCase(1, false)]
    [TestCase(2, false)]
    [TestCase(3, true)]
    public void EditCommand_IsAvailableOnlyForFuturePromotion(int promotionId, bool expected)
    {
        var viewModel = Create();

        viewModel.SelectedPromotion = viewModel.Items.Single(p => p.PromotionId == promotionId);

        Assert.That(viewModel.EditCommand.CanExecute(null), Is.EqualTo(expected));
    }

    [Test]
    public void EditCommand_WithoutSelection_IsDisabled() =>
        Assert.That(Create().EditCommand.CanExecute(null), Is.False);

    [Test]
    public void ProductsCommand_RequiresSelection()
    {
        var viewModel = Create();
        Assert.That(viewModel.ProductsCommand.CanExecute(null), Is.False);

        viewModel.SelectedPromotion = viewModel.Items[0];

        Assert.That(viewModel.ProductsCommand.CanExecute(null), Is.True);
    }

    [Test]
    public void CreateCommand_NavigatesToEditPage()
    {
        Create().CreateCommand.Execute(null);

        _navigation.Verify(n => n.NavigateTo(It.IsAny<Action<PromotionEditViewModel>>()), Times.Once);
    }

    [Test]
    public void Load_ServiceFails_ShowsErrorDialog()
    {
        _service.Setup(s => s.GetPromotions(It.IsAny<PromotionStatus?>()))
            .Throws(new BusinessRuleException("Недостатньо прав"));

        Create();

        _dialogs.Verify(d => d.ShowError("Недостатньо прав"), Times.Once);
    }
}
