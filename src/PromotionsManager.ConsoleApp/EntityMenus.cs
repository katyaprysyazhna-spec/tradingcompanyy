using PromotionsManager.DAL.Entities;
using PromotionsManager.DAL.Interfaces;

namespace PromotionsManager.ConsoleApp;

/// <summary>Інтерактивна демонстрація CRUD через DAL-класи для кожної сутності.</summary>
public static class EntityMenus
{
    // ---------- Ролі ----------
    public static void Roles(IRoleDal dal) => MenuRunner.Run(
        "Ролі (tblroles)",
        list: () =>
        {
            foreach (var r in dal.GetAll())
            {
                Console.WriteLine($"  {r.RoleId,4} | {r.Name}");
            }
        },
        get: () =>
        {
            var r = dal.GetById(Input.Int("RoleId"));
            Console.WriteLine(r is null ? "  не знайдено." : $"  {r.RoleId} | {r.Name}");
        },
        add: () =>
        {
            var r = dal.Add(new Role { Name = Input.Text("Назва ролі") });
            Console.WriteLine($"  додано, RoleId = {r.RoleId}");
        },
        update: () =>
        {
            var r = dal.GetById(Input.Int("RoleId"));
            if (r is null)
            {
                Console.WriteLine("  не знайдено.");
                return;
            }

            r.Name = Input.Text("Назва ролі", r.Name);
            Console.WriteLine(dal.Update(r) ? "  оновлено." : "  не знайдено.");
        },
        delete: () =>
            Console.WriteLine(dal.Delete(Input.Int("RoleId")) ? "  видалено." : "  не знайдено."));

    // ---------- Користувачі ----------
    public static void Users(IUserDal dal) => MenuRunner.Run(
        "Користувачі (tblusers)",
        list: () =>
        {
            foreach (var u in dal.GetAll())
            {
                Console.WriteLine(Describe(u));
            }
        },
        get: () =>
        {
            var u = dal.GetById(Input.Int("UserId"));
            Console.WriteLine(u is null ? "  не знайдено." : Describe(u));
        },
        add: () =>
        {
            var salt = Guid.NewGuid();
            var login = Input.Text("Логін");
            var password = Input.Text("Пароль");
            var u = dal.Add(new User
            {
                Login = login,
                PasswordSalt = salt,
                PasswordHash = PasswordHasher.Hash(password, salt),
                FirstName = Input.Text("Ім'я"),
                LastName = Input.Text("Прізвище"),
                Email = Input.Text("Email"),
                RoleId = Input.Int("RoleId"),
                IsActive = Input.Bool("Активний", true)
            });
            Console.WriteLine($"  додано, UserId = {u.UserId}");
        },
        update: () =>
        {
            var u = dal.GetById(Input.Int("UserId"));
            if (u is null)
            {
                Console.WriteLine("  не знайдено.");
                return;
            }

            u.Login = Input.Text("Логін", u.Login);
            u.FirstName = Input.Text("Ім'я", u.FirstName);
            u.LastName = Input.Text("Прізвище", u.LastName);
            u.Email = Input.Text("Email", u.Email);
            u.RoleId = Input.Int("RoleId", u.RoleId);
            u.IsActive = Input.Bool("Активний", u.IsActive);

            Console.Write("  Новий пароль (Enter — не змінювати): ");
            var newPassword = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(newPassword))
            {
                u.PasswordSalt = Guid.NewGuid();
                u.PasswordHash = PasswordHasher.Hash(newPassword, u.PasswordSalt);
            }

            Console.WriteLine(dal.Update(u) ? "  оновлено." : "  не знайдено.");
        },
        delete: () =>
            Console.WriteLine(dal.Delete(Input.Int("UserId")) ? "  видалено." : "  не знайдено."),
        extra: ("Перевірити пароль за логіном", () =>
        {
            var u = dal.GetByLogin(Input.Text("Логін"));
            if (u is null)
            {
                Console.WriteLine("  користувача не знайдено.");
                return;
            }

            var ok = PasswordHasher.Verify(Input.Text("Пароль"), u.PasswordHash, u.PasswordSalt);
            Console.WriteLine(ok ? "  пароль вірний." : "  пароль невірний.");
        }));

    private static string Describe(User u) =>
        $"  {u.UserId,4} | {u.Login,-12} | {u.FirstName} {u.LastName} | {u.Email} | RoleId={u.RoleId} | активний: {(u.IsActive ? "так" : "ні")}";

    // ---------- Категорії ----------
    public static void Categories(ICategoryDal dal) => MenuRunner.Run(
        "Категорії (tblcategories)",
        list: () =>
        {
            foreach (var c in dal.GetAll())
            {
                Console.WriteLine($"  {c.CategoryId,4} | {c.Name}");
            }
        },
        get: () =>
        {
            var c = dal.GetById(Input.Int("CategoryId"));
            Console.WriteLine(c is null ? "  не знайдено." : $"  {c.CategoryId} | {c.Name}");
        },
        add: () =>
        {
            var c = dal.Add(new Category { Name = Input.Text("Назва категорії") });
            Console.WriteLine($"  додано, CategoryId = {c.CategoryId}");
        },
        update: () =>
        {
            var c = dal.GetById(Input.Int("CategoryId"));
            if (c is null)
            {
                Console.WriteLine("  не знайдено.");
                return;
            }

            c.Name = Input.Text("Назва категорії", c.Name);
            Console.WriteLine(dal.Update(c) ? "  оновлено." : "  не знайдено.");
        },
        delete: () =>
            Console.WriteLine(dal.Delete(Input.Int("CategoryId")) ? "  видалено." : "  не знайдено."));

    // ---------- Товари ----------
    public static void Products(IProductDal dal) => MenuRunner.Run(
        "Товари (tblproducts)",
        list: () =>
        {
            foreach (var p in dal.GetAll())
            {
                Console.WriteLine(Describe(p));
            }
        },
        get: () =>
        {
            var p = dal.GetById(Input.Int("ProductId"));
            Console.WriteLine(p is null ? "  не знайдено." : Describe(p));
        },
        add: () =>
        {
            var p = dal.Add(new Product
            {
                CategoryId = Input.Int("CategoryId"),
                Name = Input.Text("Назва товару"),
                PurchasePrice = Input.Decimal("Закупівельна ціна"),
                SalePrice = Input.Decimal("Ціна продажу"),
                IsBlocked = Input.Bool("Заблокований", false)
            });
            Console.WriteLine($"  додано, ProductId = {p.ProductId}");
        },
        update: () =>
        {
            var p = dal.GetById(Input.Int("ProductId"));
            if (p is null)
            {
                Console.WriteLine("  не знайдено.");
                return;
            }

            p.CategoryId = Input.Int("CategoryId", p.CategoryId);
            p.Name = Input.Text("Назва товару", p.Name);
            p.PurchasePrice = Input.Decimal("Закупівельна ціна", p.PurchasePrice);
            p.SalePrice = Input.Decimal("Ціна продажу", p.SalePrice);
            p.IsBlocked = Input.Bool("Заблокований", p.IsBlocked);
            Console.WriteLine(dal.Update(p) ? "  оновлено." : "  не знайдено.");
        },
        delete: () =>
            Console.WriteLine(dal.Delete(Input.Int("ProductId")) ? "  видалено." : "  не знайдено."),
        extra: ("Показати товари категорії", () =>
        {
            foreach (var p in dal.GetByCategory(Input.Int("CategoryId")))
            {
                Console.WriteLine(Describe(p));
            }
        }));

    private static string Describe(Product p) =>
        $"  {p.ProductId,4} | {p.Name,-30} | кат. {p.CategoryId} | закуп. {p.PurchasePrice} | продаж {p.SalePrice} | заблок.: {(p.IsBlocked ? "так" : "ні")}";

    // ---------- Акції ----------
    public static void Promotions(IPromotionDal dal) => MenuRunner.Run(
        "Акції (tblpromotions)",
        list: () =>
        {
            foreach (var p in dal.GetAll())
            {
                Console.WriteLine(Describe(p));
            }
        },
        get: () =>
        {
            var p = dal.GetById(Input.Int("PromotionId"));
            Console.WriteLine(p is null ? "  не знайдено." : Describe(p));
        },
        add: () =>
        {
            var p = dal.Add(new Promotion
            {
                Name = Input.Text("Назва акції"),
                Description = Input.OptionalText("Опис"),
                StartDate = Input.Date("Дата початку"),
                EndDate = Input.Date("Дата закінчення"),
                CreatedByUserId = Input.Int("UserId автора")
            });
            Console.WriteLine($"  додано, PromotionId = {p.PromotionId}");
        },
        update: () =>
        {
            var p = dal.GetById(Input.Int("PromotionId"));
            if (p is null)
            {
                Console.WriteLine("  не знайдено.");
                return;
            }

            p.Name = Input.Text("Назва акції", p.Name);
            p.Description = Input.OptionalText("Опис", p.Description);
            p.StartDate = Input.Date("Дата початку", p.StartDate);
            p.EndDate = Input.Date("Дата закінчення", p.EndDate);
            p.CreatedByUserId = Input.Int("UserId автора", p.CreatedByUserId);
            Console.WriteLine(dal.Update(p) ? "  оновлено." : "  не знайдено.");
        },
        delete: () =>
            Console.WriteLine(dal.Delete(Input.Int("PromotionId")) ? "  видалено." : "  не знайдено."),
        extra: ("Акції, що діють у періоді", () =>
        {
            var from = Input.Date("Від");
            var to = Input.Date("До");
            foreach (var p in dal.GetByPeriod(from, to))
            {
                Console.WriteLine(Describe(p));
            }
        }));

    private static string Describe(Promotion p) =>
        $"  {p.PromotionId,4} | {p.Name,-30} | {p.StartDate:yyyy-MM-dd} — {p.EndDate:yyyy-MM-dd} | автор UserId={p.CreatedByUserId}";

    // ---------- Товари в акціях ----------
    public static void PromotionProducts(IPromotionProductDal dal) => MenuRunner.Run(
        "Товари в акціях (tblpromotionproducts)",
        list: () =>
        {
            foreach (var x in dal.GetAll())
            {
                Console.WriteLine(Describe(x));
            }
        },
        get: () =>
        {
            var x = dal.GetById(Input.Int("PromotionId"), Input.Int("ProductId"));
            Console.WriteLine(x is null ? "  не знайдено." : Describe(x));
        },
        add: () =>
        {
            var x = dal.Add(new PromotionProduct
            {
                PromotionId = Input.Int("PromotionId"),
                ProductId = Input.Int("ProductId"),
                DiscountPercent = Input.Decimal("Знижка, % (0–90)")
            });
            Console.WriteLine($"  додано: акція {x.PromotionId}, товар {x.ProductId}.");
        },
        update: () =>
        {
            var x = dal.GetById(Input.Int("PromotionId"), Input.Int("ProductId"));
            if (x is null)
            {
                Console.WriteLine("  не знайдено.");
                return;
            }

            x.DiscountPercent = Input.Decimal("Знижка, %", x.DiscountPercent);
            Console.WriteLine(dal.Update(x) ? "  оновлено." : "  не знайдено.");
        },
        delete: () =>
            Console.WriteLine(
                dal.Delete(Input.Int("PromotionId"), Input.Int("ProductId")) ? "  видалено." : "  не знайдено."),
        extra: ("Показати товари акції", () =>
        {
            foreach (var x in dal.GetByPromotion(Input.Int("PromotionId")))
            {
                Console.WriteLine(Describe(x));
            }
        }));

    private static string Describe(PromotionProduct x) =>
        $"  акція {x.PromotionId,3} | товар {x.ProductId,3} | знижка {x.DiscountPercent}%";
}
