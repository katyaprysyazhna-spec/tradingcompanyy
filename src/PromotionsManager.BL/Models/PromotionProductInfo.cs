namespace PromotionsManager.BL.Models;

public sealed record PromotionProductInfo(int ProductId, string ProductName, decimal SalePrice, decimal DiscountPercent)
{
    public decimal DiscountedPrice => Math.Round(SalePrice * (100m - DiscountPercent) / 100m, 2);
}
