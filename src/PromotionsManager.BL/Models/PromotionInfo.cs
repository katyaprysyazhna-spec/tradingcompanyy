namespace PromotionsManager.BL.Models;

public sealed record PromotionInfo(
    int PromotionId,
    string Name,
    string? Description,
    DateOnly StartDate,
    DateOnly EndDate,
    PromotionStatus Status,
    int ProductCount)
{
    /// <summary>Редагувати можна тільки майбутню акцію.</summary>
    public bool CanEdit => Status == PromotionStatus.Future;
}
