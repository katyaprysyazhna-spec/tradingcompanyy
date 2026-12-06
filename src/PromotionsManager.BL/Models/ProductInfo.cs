namespace PromotionsManager.BL.Models;

public sealed record ProductInfo(int ProductId, string Name, string CategoryName, decimal SalePrice)
{
    public string DisplayName => $"{Name} ({CategoryName}) — {SalePrice:N2} грн";
}
