using Moq;
using PromotionsManager.BL;
using PromotionsManager.BL.Models;
using PromotionsManager.BL.Services;

namespace PromotionsManager.ViewModels.Tests;

[TestFixture]
public class LoginViewModelTests
{
    private Mock<IAuthService> _auth = null!;
    private Mock<INavigationService> _navigation = null!;
    private LoginViewModel _viewModel = null!;

    [SetUp]
    public void SetUp()
    {
        _auth = new Mock<IAuthService>();
        _navigation = new Mock<INavigationService>();
        _viewModel = new LoginViewModel(_auth.Object, _navigation.Object);
    }

    [Test]
    public void LoginCommand_EmptyFields_ShowsValidationErrorsAndDoesNotCallService()
    {
        _viewModel.LoginCommand.Execute(null);

        Assert.Multiple(() =>
        {
            Assert.That(_viewModel.HasErrors, Is.True);
            Assert.That(_viewModel.GetErrors(nameof(LoginViewModel.Login)).Cast<string>(), Is.Not.Empty);
            Assert.That(_viewModel.GetErrors(nameof(LoginViewModel.Password)).Cast<string>(), Is.Not.Empty);
        });
        _auth.Verify(a => a.Login(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void LoginCommand_ValidCredentials_NavigatesToMainMenu()
    {
        _auth.Setup(a => a.Login("promo", "Pass1234"))
            .Returns(new UserInfo(5, "promo", "Ірина Мельник", RoleIds.PromotionManager, "менеджер акцій"));
        _viewModel.Login = "promo";
        _viewModel.Password = "Pass1234";

        _viewModel.LoginCommand.Execute(null);

        _navigation.Verify(n => n.NavigateTo<MainMenuViewModel>(), Times.Once);
        Assert.That(_viewModel.ErrorMessage, Is.Null);
    }

    [Test]
    public void LoginCommand_ServiceRejects_ShowsMessageAndStaysOnPage()
    {
        _auth.Setup(a => a.Login(It.IsAny<string>(), It.IsAny<string>()))
            .Throws(new BusinessRuleException("Невірний логін або пароль."));
        _viewModel.Login = "promo";
        _viewModel.Password = "bad";

        _viewModel.LoginCommand.Execute(null);

        Assert.That(_viewModel.ErrorMessage, Is.EqualTo("Невірний логін або пароль."));
        _navigation.Verify(n => n.NavigateTo<MainMenuViewModel>(), Times.Never);
    }

    [Test]
    public void EditingField_ClearsPreviousErrorMessage()
    {
        _auth.Setup(a => a.Login(It.IsAny<string>(), It.IsAny<string>()))
            .Throws(new BusinessRuleException("Невірний логін або пароль."));
        _viewModel.Login = "promo";
        _viewModel.Password = "bad";
        _viewModel.LoginCommand.Execute(null);

        _viewModel.Password = "other";

        Assert.That(_viewModel.ErrorMessage, Is.Null);
    }

    [Test]
    public void Login_Cleared_RaisesValidationError()
    {
        _viewModel.Login = "x";
        _viewModel.Login = string.Empty;

        Assert.That(_viewModel.GetErrors(nameof(LoginViewModel.Login)).Cast<string>(), Is.Not.Empty);
    }
}
