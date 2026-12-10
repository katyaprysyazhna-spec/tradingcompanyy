using PromotionsManager.BL;

namespace PromotionsManager.Mvc.Infrastructure;

/// <summary>Як показувати статус акції на сторінці.</summary>
public static class StatusPresentation
{
    public static string Text(PromotionStatus status) => status switch
    {
        PromotionStatus.Past => "Минула",
        PromotionStatus.Active => "Активна",
        PromotionStatus.Future => "Майбутня",
        _ => status.ToString()
    };

    public static string Css(PromotionStatus status) => status switch
    {
        PromotionStatus.Past => "status-past",
        PromotionStatus.Active => "status-active",
        PromotionStatus.Future => "status-future",
        _ => string.Empty
    };
}
