using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using PromotionsManager.BL;
using PromotionsManager.BL.Models;
using PromotionsManager.Mvc.Infrastructure;
using System.Security.Claims;

namespace PromotionsManager.Mvc.Tests;

[TestFixture]
public class AuthorizationPolicyTests
{
    private IAuthorizationService _authorization = null!;

    [SetUp]
    public void SetUp()
    {
        var provider = new ServiceCollection()
            .AddLogging()
            .AddAuthorization(AuthorizationPolicies.Configure)
            .BuildServiceProvider();

        _authorization = provider.GetRequiredService<IAuthorizationService>();
    }

    private Task<AuthorizationResult> Check(ClaimsPrincipal user) =>
        _authorization.AuthorizeAsync(user, AuthorizationPolicies.PromotionManager);

    [Test]
    public async Task PromotionManager_IsAllowed()
    {
        var user = UserClaims.CreatePrincipal(new UserInfo(5, "promo", "Катерина Присяжна", RoleIds.PromotionManager, "менеджер акцій"));

        var result = await Check(user);

        Assert.That(result.Succeeded, Is.True);
    }

    [Test]
    public async Task Administrator_IsDenied()
    {
        var user = UserClaims.CreatePrincipal(new UserInfo(1, "admin", "Олена Коваленко", RoleIds.Administrator, "адміністратор"));

        var result = await Check(user);

        Assert.That(result.Succeeded, Is.False);
    }

    [Test]
    public async Task Anonymous_IsDenied()
    {
        var result = await Check(new ClaimsPrincipal(new ClaimsIdentity()));

        Assert.That(result.Succeeded, Is.False);
    }
}
