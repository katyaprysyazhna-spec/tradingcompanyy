using PromotionsManager.BL.Models;

namespace PromotionsManager.BL.Services;

public interface IPromotionService
{
    /// <summary>Список акцій; status = null — усі.</summary>
    IReadOnlyList<PromotionInfo> GetPromotions(PromotionStatus? status = null);

    PromotionInfo GetPromotion(int promotionId);

    PromotionInfo CreatePromotion(string name, string? description, DateOnly startDate, DateOnly endDate);

    /// <summary>Змінює акцію. Дозволено лише для майбутньої акції.</summary>
    PromotionInfo UpdatePromotion(int promotionId, string name, string? description, DateOnly startDate, DateOnly endDate);

    IReadOnlyList<PromotionProductInfo> GetPromotionProducts(int promotionId);

    /// <summary>Незаблоковані товари, яких ще немає в акції.</summary>
    IReadOnlyList<ProductInfo> GetAvailableProducts(int promotionId);

    /// <summary>Додає товар зі знижкою. Дозволено лише для майбутньої акції.</summary>
    void AddProduct(int promotionId, int productId, decimal discountPercent);

    void RemoveProduct(int promotionId, int productId);
}
