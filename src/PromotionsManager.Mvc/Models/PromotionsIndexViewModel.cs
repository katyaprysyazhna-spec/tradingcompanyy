using PromotionsManager.BL;

namespace PromotionsManager.Mvc.Models;

public class PromotionsIndexViewModel
{
    /// <summary>Вибраний фільтр; null — усі акції.</summary>
    public PromotionStatus? Status { get; set; }

    public List<PromotionListItemViewModel> Items { get; set; } = new();
}
