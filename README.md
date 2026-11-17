# Менеджер акцій (варіант 17) — IW1 Console

Рівень доступу до даних (DAL) на Entity Framework Core, тести NUnit і консольна демонстрація CRUD.

## Структура

| Папка | Призначення |
|---|---|
| `sql/01-create-and-seed.sql` | створення 6 таблиць і тестові дані (20+ рядків у кожній) |
| `docs/database-diagram.png` | діаграма бази: таблиці, колонки, типи, зв'язки |
| `src/PromotionsManager.DAL` | сутності, `PromotionsDbContext`, інтерфейси `I...Dal` і класи `...Dal` для кожної сутності |
| `tests/PromotionsManager.DAL.Tests` | тести NUnit для кожного DAL-класу |
| `src/PromotionsManager.ConsoleApp` | інтерактивна консольна програма (CRUD через DAL) |

## Запуск

```
dotnet new sln -n PromotionsManager
dotnet sln add src/PromotionsManager.DAL/PromotionsManager.DAL.csproj src/PromotionsManager.ConsoleApp/PromotionsManager.ConsoleApp.csproj tests/PromotionsManager.DAL.Tests/PromotionsManager.DAL.Tests.csproj
dotnet build
dotnet test
dotnet run --project src/PromotionsManager.ConsoleApp
```

Рядок підключення — у `src/PromotionsManager.ConsoleApp/appsettings.json` (або змінна середовища `PROMOTIONS_CONNECTION`).

## Тести

За замовчуванням тести йдуть на EF Core InMemory. Щоб прогнати ті самі тести на справжній SQL Server
(кожен тест у транзакції, яка відкочується), задайте змінну `PROMOTIONS_TEST_CONNECTION`:

PowerShell:
```
$env:PROMOTIONS_TEST_CONNECTION = "Server=localhost,1433;Database=PromotionsDb;User Id=sa;Password=...;TrustServerCertificate=True;"
dotnet test
```
