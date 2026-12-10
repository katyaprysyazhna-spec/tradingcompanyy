namespace PromotionsManager.Mvc.Models;

/// <summary>Товар у випадному списку «додати до акції».</summary>
public class ProductOptionViewModel
{
    public int ProductId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
}
