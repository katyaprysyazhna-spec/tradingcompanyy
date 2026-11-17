using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using PromotionsManager.DAL;
using PromotionsManager.DAL.Entities;

namespace PromotionsManager.DAL.Tests;

/// <summary>
/// Базовий клас для тестів DAL.
/// Якщо задано змінну середовища PROMOTIONS_TEST_CONNECTION — тести йдуть на справжню SQL Server
/// у транзакції, яка відкочується після кожного тесту (дані в БД не змінюються).
/// Інакше використовується EF Core InMemory (кожен тест — нова порожня БД).
/// </summary>
public abstract class DalTestBase
{
    public const string ConnectionVariable = "PROMOTIONS_TEST_CONNECTION";

    private IDbContextTransaction? _transaction;

    protected PromotionsDbContext Db { get; private set; } = null!;

    [SetUp]
    public void BaseSetUp()
    {
        var connectionString = Environment.GetEnvironmentVariable(ConnectionVariable);
        var builder = new DbContextOptionsBuilder<PromotionsDbContext>();

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            builder.UseInMemoryDatabase("promotions-" + Guid.NewGuid());
        }
        else
        {
            builder.UseSqlServer(connectionString);
        }

        Db = new PromotionsDbContext(builder.Options);

        if (Db.Database.IsRelational())
        {
            _transaction = Db.Database.BeginTransaction();
        }
    }

    [TearDown]
    public void BaseTearDown()
    {
        _transaction?.Rollback();
        _transaction?.Dispose();
        _transaction = null;
        Db.Dispose();
    }

    protected static string Uniq() => Guid.NewGuid().ToString("N")[..8];

    protected Role NewRole()
    {
        var role = new Role { Name = "role-" + Uniq() };
        Db.Roles.Add(role);
        Db.SaveChanges();
        return role;
    }

    protected User NewUser()
    {
        var role = NewRole();
        var user = new User
        {
            Login = "user-" + Uniq(),
            PasswordHash = new byte[] { 1, 2, 3, 4 },
            PasswordSalt = Guid.NewGuid(),
            FirstName = "Test",
            LastName = "User",
            Email = "test@example.com",
            RoleId = role.RoleId,
            IsActive = true
        };
        Db.Users.Add(user);
        Db.SaveChanges();
        return user;
    }

    protected Category NewCategory()
    {
        var category = new Category { Name = "category-" + Uniq() };
        Db.Categories.Add(category);
        Db.SaveChanges();
        return category;
    }

    protected Product NewProduct()
    {
        var category = NewCategory();
        var product = new Product
        {
            CategoryId = category.CategoryId,
            Name = "product-" + Uniq(),
            PurchasePrice = 10m,
            SalePrice = 15m,
            IsBlocked = false
        };
        Db.Products.Add(product);
        Db.SaveChanges();
        return product;
    }

    protected Promotion NewPromotion(DateOnly? start = null, DateOnly? end = null)
    {
        var user = NewUser();
        var promotion = new Promotion
        {
            Name = "promotion-" + Uniq(),
            Description = "test description",
            StartDate = start ?? new DateOnly(2100, 1, 1),
            EndDate = end ?? new DateOnly(2100, 1, 10),
            CreatedByUserId = user.UserId
        };
        Db.Promotions.Add(promotion);
        Db.SaveChanges();
        return promotion;
    }
}
