using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using PromotionsManager.BL;
using PromotionsManager.BL.Models;
using PromotionsManager.BL.Services;
using PromotionsManager.Mvc.Controllers;
using PromotionsManager.Mvc.Models;

namespace PromotionsManager.Mvc.Tests;

[TestFixture]
public class AccountControllerTests
{
    private Mock<IAuthService> _auth = null!;
    private Mock<IAuthenticationService> _authentication = null!;
    private Mock<IUrlHelper> _url = null!;
    private DefaultHttpContext _http = null!;
    private AccountController _controller = null!;

    private static readonly UserInfo Manager = new(5, "promo", "Катерина Присяжна", RoleIds.PromotionManager, "менеджер акцій");
    private static readonly UserInfo Admin = new(1, "admin", "Олена Коваленко", RoleIds.Administrator, "адміністратор");

    [SetUp]
    public void SetUp()
    {
        _auth = new Mock<IAuthService>();

        _authentication = new Mock<IAuthenticationService>();
        _authentication
            .Setup(a => a.SignInAsync(It.IsAny<HttpContext>(), It.IsAny<string?>(), It.IsAny<ClaimsPrincipal>(), It.IsAny<AuthenticationProperties?>()))
            .Returns(Task.CompletedTask);
        _authentication
            .Setup(a => a.SignOutAsync(It.IsAny<HttpContext>(), It.IsAny<string?>(), It.IsAny<AuthenticationProperties?>()))
            .Returns(Task.CompletedTask);

        _url = new Mock<IUrlHelper>();
        _url.Setup(u => u.IsLocalUrl(It.IsAny<string?>()))
            .Returns<string?>(value => value is not null && value.StartsWith('/') && !value.StartsWith("//"));

        var services = new ServiceCollection()
            .AddSingleton<IAuthenticationService>(_authentication.Object)
            .BuildServiceProvider();

        _http = new DefaultHttpContext { RequestServices = services };

        _controller = new AccountController(_auth.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = _http },
            Url = _url.Object,
            // View() звертається до TempData, тому дамо йому заглушку сховища
            TempData = new TempDataDictionary(_http, Mock.Of<ITempDataProvider>())
        };
    }

    private void VerifySignedIn(Times times) =>
        _authentication.Verify(a => a.SignInAsync(
            It.IsAny<HttpContext>(),
            CookieAuthenticationDefaults.AuthenticationScheme,
            It.IsAny<ClaimsPrincipal>(),
            It.IsAny<AuthenticationProperties?>()), times);

    [Test]
    public void Login_Get_Anonymous_ShowsForm()
    {
        var result = _controller.Login("/Promotions") as ViewResult;
        var model = result!.Model as LoginViewModel;

        Assert.That(model!.ReturnUrl, Is.EqualTo("/Promotions"));
    }

    [Test]
    public void Login_Get_AlreadySignedIn_RedirectsHome()
    {
        _http.User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "promo") }, "test"));

        var result = _controller.Login() as RedirectToActionResult;

        Assert.Multiple(() =>
        {
            Assert.That(result!.ActionName, Is.EqualTo("Index"));
            Assert.That(result.ControllerName, Is.EqualTo("Home"));
        });
    }

    [Test]
    public async Task Login_Post_ValidManager_SignsInAndRedirectsHome()
    {
        _auth.Setup(a => a.Authenticate("promo", "Pass1234")).Returns(Manager);

        var result = await _controller.Login(new LoginViewModel { Login = "promo", Password = "Pass1234" });

        Assert.That(result, Is.TypeOf<RedirectToActionResult>());
        VerifySignedIn(Times.Once());
    }

    [Test]
    public async Task Login_Post_UserWithoutPrivileges_IsStillSignedIn()
    {
        // вхід дозволено всім; доступ до сторінок акцій обмежує політика авторизації
        _auth.Setup(a => a.Authenticate("admin", "Pass1234")).Returns(Admin);

        var result = await _controller.Login(new LoginViewModel { Login = "admin", Password = "Pass1234" });

        Assert.That(result, Is.TypeOf<RedirectToActionResult>());
        VerifySignedIn(Times.Once());
    }

    [Test]
    public async Task Login_Post_LocalReturnUrl_RedirectsThere()
    {
        _auth.Setup(a => a.Authenticate("promo", "Pass1234")).Returns(Manager);

        var result = await _controller.Login(
            new LoginViewModel { Login = "promo", Password = "Pass1234", ReturnUrl = "/Promotions" });

        Assert.That(result, Is.TypeOf<LocalRedirectResult>());
        Assert.That(((LocalRedirectResult)result).Url, Is.EqualTo("/Promotions"));
    }

    [Test]
    public async Task Login_Post_ExternalReturnUrl_IsIgnored()
    {
        _auth.Setup(a => a.Authenticate("promo", "Pass1234")).Returns(Manager);

        var result = await _controller.Login(
            new LoginViewModel { Login = "promo", Password = "Pass1234", ReturnUrl = "https://evil.example/" });

        Assert.That(result, Is.TypeOf<RedirectToActionResult>());
    }

    [Test]
    public async Task Login_Post_WrongCredentials_ShowsErrorAndDoesNotSignIn()
    {
        _auth.Setup(a => a.Authenticate("promo", "bad")).Throws(new BusinessRuleException("Невірний логін або пароль."));

        var model = new LoginViewModel { Login = "promo", Password = "bad" };
        var result = await _controller.Login(model) as ViewResult;

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.Not.Null);
            Assert.That(_controller.ModelState[string.Empty]!.Errors[0].ErrorMessage, Is.EqualTo("Невірний логін або пароль."));
            Assert.That(model.Password, Is.Empty);
        });
        VerifySignedIn(Times.Never());
    }

    [Test]
    public async Task Login_Post_InvalidModel_ReturnsViewWithoutAuthenticating()
    {
        _controller.ModelState.AddModelError("Login", "Введіть логін.");

        var result = await _controller.Login(new LoginViewModel());

        Assert.That(result, Is.TypeOf<ViewResult>());
        _auth.Verify(a => a.Authenticate(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Test]
    public async Task Logout_SignsOutAndRedirectsToLogin()
    {
        var result = await _controller.Logout() as RedirectToActionResult;

        Assert.That(result!.ActionName, Is.EqualTo(nameof(AccountController.Login)));
        _authentication.Verify(a => a.SignOutAsync(
            It.IsAny<HttpContext>(),
            CookieAuthenticationDefaults.AuthenticationScheme,
            It.IsAny<AuthenticationProperties?>()), Times.Once);
    }

    [Test]
    public void AccessDenied_Returns403()
    {
        var result = _controller.AccessDenied();

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.TypeOf<ViewResult>());
            Assert.That(_http.Response.StatusCode, Is.EqualTo(StatusCodes.Status403Forbidden));
        });
    }
}
