namespace PromotionsManager.Mvc.Models;

public class PromotionListItemViewModel
{
    public int PromotionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public string StatusCss { get; set; } = string.Empty;
    public int ProductCount { get; set; }

    /// <summary>Редагувати й змінювати склад можна лише майбутню акцію.</summary>
    public bool CanEdit { get; set; }
}
