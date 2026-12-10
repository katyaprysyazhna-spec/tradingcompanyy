using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Moq;
using PromotionsManager.BL;
using PromotionsManager.BL.Models;
using PromotionsManager.Mvc.Infrastructure;

namespace PromotionsManager.Mvc.Tests;

[TestFixture]
public class UserClaimsTests
{
    private static readonly UserInfo Manager = new(5, "promo", "Катерина Присяжна", RoleIds.PromotionManager, "менеджер акцій");

    [Test]
    public void Principal_RoundTripsUserInfo()
    {
        var principal = UserClaims.CreatePrincipal(Manager);

        var restored = UserClaims.ToUserInfo(principal);

        Assert.Multiple(() =>
        {
            Assert.That(principal.Identity!.IsAuthenticated, Is.True);
            Assert.That(restored, Is.EqualTo(Manager));
        });
    }

    [Test]
    public void ToUserInfo_Anonymous_ReturnsNull()
    {
        Assert.Multiple(() =>
        {
            Assert.That(UserClaims.ToUserInfo(null), Is.Null);
            Assert.That(UserClaims.ToUserInfo(new ClaimsPrincipal(new ClaimsIdentity())), Is.Null);
        });
    }

    [Test]
    public void IsPromotionManager_DependsOnRole()
    {
        var admin = new UserInfo(1, "admin", "Олена Коваленко", RoleIds.Administrator, "адміністратор");

        Assert.Multiple(() =>
        {
            Assert.That(UserClaims.CreatePrincipal(Manager).IsPromotionManager(), Is.True);
            Assert.That(UserClaims.CreatePrincipal(admin).IsPromotionManager(), Is.False);
        });
    }

    [Test]
    public void Helpers_ReturnNameAndRole()
    {
        var principal = UserClaims.CreatePrincipal(Manager);

        Assert.Multiple(() =>
        {
            Assert.That(principal.GetFullName(), Is.EqualTo("Катерина Присяжна"));
            Assert.That(principal.GetRoleName(), Is.EqualTo("менеджер акцій"));
        });
    }

    [Test]
    public void HttpUserSession_ReadsCurrentUserFromRequest()
    {
        var accessor = new Mock<IHttpContextAccessor>();
        accessor.Setup(a => a.HttpContext).Returns(new DefaultHttpContext { User = UserClaims.CreatePrincipal(Manager) });
        var session = new HttpUserSession(accessor.Object);

        Assert.Multiple(() =>
        {
            Assert.That(session.IsAuthenticated, Is.True);
            Assert.That(session.CurrentUser, Is.EqualTo(Manager));
            Assert.That(session.IsInRole(RoleIds.PromotionManager), Is.True);
            Assert.That(session.IsInRole(RoleIds.Administrator), Is.False);
        });
    }

    [Test]
    public void HttpUserSession_NoHttpContext_IsNotAuthenticated()
    {
        var accessor = new Mock<IHttpContextAccessor>();
        accessor.Setup(a => a.HttpContext).Returns((HttpContext?)null);
        var session = new HttpUserSession(accessor.Object);

        Assert.Multiple(() =>
        {
            Assert.That(session.IsAuthenticated, Is.False);
            Assert.That(session.CurrentUser, Is.Null);
            Assert.That(session.IsInRole(RoleIds.PromotionManager), Is.False);
        });
    }

    [Test]
    public void HttpUserSession_SignInAndSignOut_AreNotSupported()
    {
        var session = new HttpUserSession(Mock.Of<IHttpContextAccessor>());

        Assert.Multiple(() =>
        {
            Assert.Throws<NotSupportedException>(() => session.SignIn(Manager));
            Assert.Throws<NotSupportedException>(() => session.SignOut());
        });
    }
}
