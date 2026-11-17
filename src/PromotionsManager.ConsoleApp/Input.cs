using System.Globalization;

namespace PromotionsManager.ConsoleApp;

/// <summary>Допоміжні методи введення. Якщо передано current — порожній ввід залишає поточне значення.</summary>
public static class Input
{
    public static string Text(string prompt, string? current = null)
    {
        while (true)
        {
            Console.Write(current is null ? $"  {prompt}: " : $"  {prompt} [{current}]: ");
            var s = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(s))
            {
                return s;
            }

            if (current is not null)
            {
                return current;
            }

            Console.WriteLine("  значення не може бути порожнім.");
        }
    }

    /// <summary>Необов'язковий текст: Enter — залишити поточне, «-» — очистити.</summary>
    public static string? OptionalText(string prompt, string? current = null)
    {
        Console.Write($"  {prompt} [{current ?? "порожньо"}] (Enter — залишити, «-» — очистити): ");
        var s = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(s))
        {
            return current;
        }

        return s == "-" ? null : s;
    }

    public static int Int(string prompt, int? current = null)
    {
        while (true)
        {
            Console.Write(current is null ? $"  {prompt}: " : $"  {prompt} [{current}]: ");
            var s = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(s) && current is not null)
            {
                return current.Value;
            }

            if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
            {
                return value;
            }

            Console.WriteLine("  введіть ціле число.");
        }
    }

    public static decimal Decimal(string prompt, decimal? current = null)
    {
        while (true)
        {
            Console.Write(current is null ? $"  {prompt}: " : $"  {prompt} [{current}]: ");
            var s = Console.ReadLine()?.Trim().Replace(',', '.');
            if (string.IsNullOrEmpty(s) && current is not null)
            {
                return current.Value;
            }

            if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var value))
            {
                return value;
            }

            Console.WriteLine("  введіть число (наприклад, 125.50).");
        }
    }

    public static DateOnly Date(string prompt, DateOnly? current = null)
    {
        while (true)
        {
            Console.Write(current is null
                ? $"  {prompt} (рррр-мм-дд): "
                : $"  {prompt} (рррр-мм-дд) [{current:yyyy-MM-dd}]: ");
            var s = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(s) && current is not null)
            {
                return current.Value;
            }

            if (DateOnly.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var value))
            {
                return value;
            }

            Console.WriteLine("  формат дати: рррр-мм-дд, наприклад 2026-12-31.");
        }
    }

    public static bool Bool(string prompt, bool? current = null)
    {
        while (true)
        {
            var hint = current is null ? "т/н" : $"т/н, зараз: {(current.Value ? "так" : "ні")}";
            Console.Write($"  {prompt} ({hint}): ");
            var s = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(s) && current is not null)
            {
                return current.Value;
            }

            if (s is "т" or "так" or "y" or "yes" or "1")
            {
                return true;
            }

            if (s is "н" or "ні" or "n" or "no" or "0")
            {
                return false;
            }

            Console.WriteLine("  введіть «т» або «н».");
        }
    }
}
