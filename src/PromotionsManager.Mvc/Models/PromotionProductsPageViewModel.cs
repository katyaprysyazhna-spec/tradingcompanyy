namespace PromotionsManager.Mvc.Models;

/// <summary>Сторінка «товари акції»: акція, її товари, доступні товари й форма додавання.</summary>
public class PromotionProductsPageViewModel
{
    public PromotionListItemViewModel Promotion { get; set; } = new();
    public List<PromotionProductViewModel> Products { get; set; } = new();
    public List<ProductOptionViewModel> AvailableProducts { get; set; } = new();
    public AddProductViewModel AddProduct { get; set; } = new();
}
