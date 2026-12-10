using System.Globalization;
using AutoMapper;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using PromotionsManager.BL;
using PromotionsManager.BL.Services;
using PromotionsManager.DAL;
using PromotionsManager.DAL.Ef;
using PromotionsManager.DAL.Interfaces;
using PromotionsManager.Mvc.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("PromotionsDb")
    ?? throw new InvalidOperationException("У appsettings.json немає рядка підключення ConnectionStrings:PromotionsDb.");

// ---------- MVC ----------
builder.Services.AddControllersWithViews(options =>
{
    // усі POST-запити захищені antiforgery-токеном
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());

    // повідомлення про помилки прив'язки даних — українською
    var messages = options.ModelBindingMessageProvider;
    messages.SetValueMustBeANumberAccessor(field => $"Поле «{field}» має містити число.");
    messages.SetAttemptedValueIsInvalidAccessor((value, field) => $"Значення «{value}» некоректне для поля «{field}».");
    messages.SetValueIsInvalidAccessor(value => $"Значення «{value}» некоректне.");
    messages.SetValueMustNotBeNullAccessor(field => $"Заповніть поле «{field}».");
    messages.SetUnknownValueIsInvalidAccessor(field => $"Для поля «{field}» вибрано недопустиме значення.");
});

// ---------- база даних і DAL (на час одного запиту) ----------
builder.Services.AddDbContext<PromotionsDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddScoped<IRoleDal, RoleDal>();
builder.Services.AddScoped<IUserDal, UserDal>();
builder.Services.AddScoped<ICategoryDal, CategoryDal>();
builder.Services.AddScoped<IProductDal, ProductDal>();
builder.Services.AddScoped<IPromotionDal, PromotionDal>();
builder.Services.AddScoped<IPromotionProductDal, PromotionProductDal>();

// ---------- бізнес-логіка (ті самі класи, що й у WPF) ----------
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserSession, HttpUserSession>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPromotionService, PromotionService>();

// ---------- AutoMapper: DTO бізнес-логіки <-> моделі представлення ----------
var mapperConfiguration = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
builder.Services.AddSingleton<IMapper>(mapperConfiguration.CreateMapper());

// ---------- автентифікація (cookie) і авторизація (політика за роллю) ----------
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "PromotionsManager.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization(AuthorizationPolicies.Configure);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// введення чисел і дат — в інваріантному форматі (1234.5, 2026-12-31), як відправляють поля HTML-форм
var invariant = new[] { CultureInfo.InvariantCulture };
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(CultureInfo.InvariantCulture),
    SupportedCultures = invariant,
    SupportedUICultures = invariant
});

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

// потрібно, щоб тести могли запускати застосунок (WebApplicationFactory)
public partial class Program;
