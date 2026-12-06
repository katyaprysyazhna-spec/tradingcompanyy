namespace PromotionsManager.BL;

public enum PromotionStatus
{
    Past,
    Active,
    Future
}

/// <summary>Статус акції не зберігається в БД, а обчислюється за датами.</summary>
public static class PromotionStatusCalculator
{
    public static PromotionStatus GetStatus(DateOnly startDate, DateOnly endDate, DateOnly today)
    {
        if (today < startDate)
        {
            return PromotionStatus.Future;
        }

        return today > endDate ? PromotionStatus.Past : PromotionStatus.Active;
    }
}
