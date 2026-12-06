using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Markup;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PromotionsManager.BL.Services;
using PromotionsManager.DAL;
using PromotionsManager.DAL.Ef;
using PromotionsManager.DAL.Interfaces;
using PromotionsManager.ViewModels;
using PromotionsManager.Wpf.Services;

namespace PromotionsManager.Wpf;

public partial class App : Application
{
    private ServiceProvider? _provider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // українські дати та числа в усьому застосунку
        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage("uk-UA")));
        CultureInfo.CurrentCulture = new CultureInfo("uk-UA");
        CultureInfo.CurrentUICulture = new CultureInfo("uk-UA");

        try
        {
            var services = new ServiceCollection();
            ConfigureServices(services, ReadConnectionString());

            // ValidateOnBuild перевіряє, що всі залежності можна створити ще до запуску вікон
            _provider = services.BuildServiceProvider(new ServiceProviderOptions
            {
                ValidateOnBuild = true,
                ValidateScopes = true
            });

            var db = _provider.GetRequiredService<PromotionsDbContext>();
            if (!db.Database.CanConnect())
            {
                ShowFatal("Не вдалося підключитися до бази даних PromotionsDb.\n\n" +
                          "Перевірте, що запущено службу SQL Server (SQLEXPRESS) і що рядок підключення в appsettings.json правильний.");
                return;
            }

            var window = _provider.GetRequiredService<MainWindow>();
            MainWindow = window;
            window.Show();
            _provider.GetRequiredService<ShellViewModel>().Start();
        }
        catch (Exception ex)
        {
            ShowFatal("Не вдалося запустити застосунок:\n\n" + ex.Message);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _provider?.Dispose();
        base.OnExit(e);
    }

    private static void ConfigureServices(IServiceCollection services, string connectionString)
    {
        // база даних і шар доступу до даних
        services.AddDbContext<PromotionsDbContext>(
            options => options.UseSqlServer(connectionString),
            ServiceLifetime.Singleton,
            ServiceLifetime.Singleton);

        services.AddSingleton<IRoleDal, RoleDal>();
        services.AddSingleton<IUserDal, UserDal>();
        services.AddSingleton<ICategoryDal, CategoryDal>();
        services.AddSingleton<IProductDal, ProductDal>();
        services.AddSingleton<IPromotionDal, PromotionDal>();
        services.AddSingleton<IPromotionProductDal, PromotionProductDal>();

        // бізнес-логіка
        services.AddSingleton<TimeProvider>(TimeProvider.System);
        services.AddSingleton<IUserSession, UserSession>();
        services.AddSingleton<IAuthService, AuthService>();
        services.AddSingleton<IPromotionService, PromotionService>();

        // інфраструктура інтерфейсу
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IDialogService, WpfDialogService>();

        // view models: головна — одна на застосунок, сторінки створюються при кожному переході
        services.AddSingleton<ShellViewModel>();
        services.AddTransient<LoginViewModel>();
        services.AddTransient<MainMenuViewModel>();
        services.AddTransient<PromotionsListViewModel>();
        services.AddTransient<PromotionEditViewModel>();
        services.AddTransient<PromotionProductsViewModel>();

        services.AddTransient<MainWindow>();
    }

    private static string ReadConnectionString()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        return document.RootElement
                   .GetProperty("ConnectionStrings")
                   .GetProperty("PromotionsDb")
                   .GetString()
               ?? throw new InvalidOperationException("У appsettings.json немає рядка підключення PromotionsDb.");
    }

    private void ShowFatal(string message)
    {
        MessageBox.Show(message, "Менеджер акцій", MessageBoxButton.OK, MessageBoxImage.Error);
        Shutdown();
    }
}
