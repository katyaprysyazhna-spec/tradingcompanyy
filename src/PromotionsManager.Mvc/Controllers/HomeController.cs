using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PromotionsManager.Mvc.Controllers;

[Authorize]
public class HomeController : Controller
{
    /// <summary>Стартова сторінка з меню. Бачать усі, хто увійшов; пункти меню залежать від ролі.</summary>
    public IActionResult Index() => View();

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
