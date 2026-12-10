using System.Globalization;

namespace PromotionsManager.Mvc.Infrastructure;

/// <summary>Українське відображення дат і грошей (сервер працює з інваріантною культурою для введення).</summary>
public static class Formatting
{
    private static readonly CultureInfo Ua = new("uk-UA");

    public static string Date(DateOnly date) => date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

    public static string Money(decimal value) => value.ToString("N2", Ua) + " грн";

    public static string Percent(decimal value) => value.ToString("0.##", Ua) + " %";
}
