# Менеджер акцій (варіант 17) — IW1 Console + IW2 WPF + IW3 MVC

Рівень доступу до даних (DAL) на Entity Framework Core, тести NUnit, консольна демонстрація CRUD (IW1)
WPF-застосунок ролі «Менеджер акцій» за патерном MVVM (IW2) і веб-застосунок ASP.NET Core MVC тієї ж ролі (IW3).

## Структура

| Папка | Призначення |
|---|---|
| `sql/01-create-and-seed.sql` | створення 6 таблиць і тестові дані (20+ рядків у кожній) |
| `docs/database-diagram.png` | діаграма бази: таблиці, колонки, типи, зв'язки |
| `src/PromotionsManager.DAL` | сутності, `PromotionsDbContext`, інтерфейси `I...Dal` і класи `...Dal` для кожної сутності |
| `tests/PromotionsManager.DAL.Tests` | тести NUnit для кожного DAL-класу (IW1) |
| `src/PromotionsManager.ConsoleApp` | інтерактивна консольна програма (CRUD через DAL) (IW1) |
| `src/PromotionsManager.BL` | бізнес-логіка: автентифікація, сесія, акції, правила (IW2) |
| `src/PromotionsManager.ViewModels` | MVVM: ViewModel-и, `RelayCommand` (ICommand), валідація, навігація (IW2) |
| `src/PromotionsManager.Wpf` | WPF-застосунок: вікна, стилі, шаблони, DI-контейнер (IW2) |
| `tests/PromotionsManager.BL.Tests` | модульні тести бізнес-логіки (IW2) |
| `tests/PromotionsManager.ViewModels.Tests` | тести ViewModel-ів (IW2) |
| `src/PromotionsManager.Mvc` | ASP.NET Core MVC: контролери, моделі представлення, AutoMapper, DI, cookie-автентифікація, політика авторизації (IW3) |
| `tests/PromotionsManager.Mvc.Tests` | тести контролерів, валідації, мапінгу й авторизації (IW3) |

## IW2: що вміє роль «Менеджер акцій»

1. Вхід (логін / пароль, PBKDF2). Інші ролі отримують відмову в доступі.
2. Стартова сторінка з меню.
3. Список акцій із фільтром за статусом: усі / минулі / активні / майбутні (статус обчислюється за датами).
4. Створення акції (назва, опис, дати; дата початку не раніше сьогодні).
5. Редагування **лише майбутньої** акції (правило перевіряється в бізнес-логіці та блокує кнопку в інтерфейсі).
6. Додавання товарів до акції зі знижкою (0 < знижка ≤ 90 %), вилучення товарів; склад змінюється лише в майбутній акції.
7. Вихід із системи.

Технічні вимоги: Dependency Injection (`Microsoft.Extensions.DependencyInjection`, `ValidateOnBuild`),
MVVM з командами `ICommand`, валідація даних (`INotifyDataErrorInfo`), стилі й шаблони (`Styles/`, `ControlTemplate`, `DataTemplate`),
модульні тести з Moq.

### Облікові записи для перевірки

Пароль усіх користувачів: `Pass1234`.

| Логін | Роль | Результат входу |
|---|---|---|
| `promo`, `promo2` | менеджер акцій | вхід дозволено |
| `admin` | адміністратор | відмова в доступі |

## IW3: ASP.NET Core MVC

Веб-застосунок тієї ж ролі «Менеджер акцій»; використовує **ті самі класи бізнес-логіки** (`PromotionsManager.BL`), що й WPF.

| Вимога | Де реалізовано |
|---|---|
| MVC-проєкт | `src/PromotionsManager.Mvc` (`Controllers`, `Models`, `Views`) |
| Класи бізнес-логіки | `IPromotionService`, `IAuthService` з `PromotionsManager.BL` |
| Інверсія залежностей | контролери отримують сервіси через конструктор; реєстрація в `Program.cs` (DbContext, DAL і сервіси — scoped) |
| AutoMapper (DTO ↔ моделі представлення) | `Infrastructure/MappingProfile.cs`: `PromotionInfo` → `PromotionListItemViewModel` / `PromotionFormViewModel` тощо |
| Валідація даних | DataAnnotations у `Models/*` (+ `IValidatableObject`), клієнтська валідація (jQuery Validation), правила бізнес-логіки показуються в формі |
| Автентифікація | cookie-автентифікація, `AccountController` |
| Авторизація | політика `PromotionManager` (`[Authorize(Policy = ...)]` на `PromotionsController`) |
| Користувачі без привілеїв | `admin` **може увійти**, але отримує сторінку «Доступ заборонено» (403) на `/Promotions`; в меню немає пунктів акцій |
| Тести контролерів | `tests/PromotionsManager.Mvc.Tests` (NUnit + Moq) |

Функції ролі: вхід, стартова сторінка з меню, список акцій, фільтр за статусом (минулі / активні / майбутні),
створення акції, редагування лише майбутньої, додавання/вилучення товарів зі знижкою, вихід.

Запуск: стартовий проєкт `PromotionsManager.Mvc`, **F5** (адреса `http://localhost:5080`).
Рядок підключення — `src/PromotionsManager.Mvc/appsettings.json`. Логіни: `promo` / `Pass1234` (повний доступ), `admin` / `Pass1234` (вхід є, доступу до акцій немає).

## Запуск (Visual Studio)

1. Виконати `sql/01-create-and-seed.sql` у SSMS (сервер `.\SQLEXPRESS`).
2. Відкрити `PromotionsManager.slnx`.
3. Рядок підключення — у `src/PromotionsManager.Wpf/appsettings.json` (та `src/PromotionsManager.ConsoleApp/appsettings.json`):
   `Server=localhost\SQLEXPRESS;Database=PromotionsDb;Trusted_Connection=True;TrustServerCertificate=True;`
4. WPF: стартовий проєкт `PromotionsManager.Wpf`, **F5**. Консоль: стартовий проєкт `PromotionsManager.ConsoleApp`, **Ctrl+F5**.
5. Тести: меню **Test → Run All Tests**.

## Запуск (командний рядок)

```
dotnet build
dotnet test
dotnet run --project src/PromotionsManager.Wpf
dotnet run --project src/PromotionsManager.ConsoleApp
```

## Тести DAL на справжньому SQL Server

За замовчуванням тести DAL йдуть на EF Core InMemory. Щоб прогнати їх на справжній SQL Server
(кожен тест у транзакції, яка відкочується), задайте змінну `PROMOTIONS_TEST_CONNECTION`:

```
$env:PROMOTIONS_TEST_CONNECTION = "Server=localhost\SQLEXPRESS;Database=PromotionsDb;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet test
```
