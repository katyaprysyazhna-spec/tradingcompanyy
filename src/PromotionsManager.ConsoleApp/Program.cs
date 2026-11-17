using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PromotionsManager.ConsoleApp;
using PromotionsManager.DAL;
using PromotionsManager.DAL.Ef;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

var connectionString = Environment.GetEnvironmentVariable("PROMOTIONS_CONNECTION")
                       ?? ReadConnectionString();

var options = new DbContextOptionsBuilder<PromotionsDbContext>()
    .UseSqlServer(connectionString)
    .Options;

using var db = new PromotionsDbContext(options);

try
{
    if (!db.Database.CanConnect())
    {
        Console.WriteLine("Не вдалося підключитися до бази даних. Перевірте, що контейнер SQL Server запущено,");
        Console.WriteLine("і рядок підключення в appsettings.json (або змінну PROMOTIONS_CONNECTION).");
        return;
    }
}
catch (Exception ex)
{
    Console.WriteLine("Помилка підключення: " + ex.Message);
    return;
}

var roleDal = new RoleDal(db);
var userDal = new UserDal(db);
var categoryDal = new CategoryDal(db);
var productDal = new ProductDal(db);
var promotionDal = new PromotionDal(db);
var promotionProductDal = new PromotionProductDal(db);

while (true)
{
    Console.WriteLine();
    Console.WriteLine("##### Менеджер акцій — демонстрація DAL (CRUD) #####");
    Console.WriteLine("  1. Ролі");
    Console.WriteLine("  2. Користувачі");
    Console.WriteLine("  3. Категорії");
    Console.WriteLine("  4. Товари");
    Console.WriteLine("  5. Акції");
    Console.WriteLine("  6. Товари в акціях");
    Console.WriteLine("  0. Вихід");
    Console.Write("Ваш вибір: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1": EntityMenus.Roles(roleDal); break;
        case "2": EntityMenus.Users(userDal); break;
        case "3": EntityMenus.Categories(categoryDal); break;
        case "4": EntityMenus.Products(productDal); break;
        case "5": EntityMenus.Promotions(promotionDal); break;
        case "6": EntityMenus.PromotionProducts(promotionProductDal); break;
        case "0": return;
        default: Console.WriteLine("  невідомий пункт меню."); break;
    }
}

static string ReadConnectionString()
{
    var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
    using var document = JsonDocument.Parse(File.ReadAllText(path));
    return document.RootElement
        .GetProperty("ConnectionStrings")
        .GetProperty("PromotionsDb")
        .GetString()!;
}
