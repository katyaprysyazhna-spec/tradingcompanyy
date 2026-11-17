using Microsoft.EntityFrameworkCore;

namespace PromotionsManager.ConsoleApp;

/// <summary>Спільний цикл меню CRUD для однієї сутності.</summary>
public static class MenuRunner
{
    public static void Run(
        string title,
        Action list,
        Action get,
        Action add,
        Action update,
        Action delete,
        (string Label, Action Handler)? extra = null)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"=== {title} ===");
            Console.WriteLine("  1. Показати всі");
            Console.WriteLine("  2. Знайти за ключем");
            Console.WriteLine("  3. Додати");
            Console.WriteLine("  4. Змінити");
            Console.WriteLine("  5. Видалити");
            if (extra is not null)
            {
                Console.WriteLine($"  6. {extra.Value.Label}");
            }

            Console.WriteLine("  0. Назад");
            Console.Write("Ваш вибір: ");

            var choice = Console.ReadLine()?.Trim();
            Action? action = choice switch
            {
                "1" => list,
                "2" => get,
                "3" => add,
                "4" => update,
                "5" => delete,
                "6" when extra is not null => extra.Value.Handler,
                _ => null
            };

            if (choice == "0")
            {
                return;
            }

            if (action is null)
            {
                Console.WriteLine("  невідомий пункт меню.");
                continue;
            }

            Execute(action);
        }
    }

    private static void Execute(Action action)
    {
        try
        {
            action();
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine("  Помилка бази даних (порушено обмеження: унікальність, зв'язок, CHECK тощо):");
            Console.WriteLine("  " + (ex.InnerException?.Message ?? ex.Message));
        }
        catch (Exception ex)
        {
            Console.WriteLine("  Помилка: " + ex.Message);
        }
    }
}
