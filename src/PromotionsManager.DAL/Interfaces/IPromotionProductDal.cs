using PromotionsManager.DAL.Entities;

namespace PromotionsManager.DAL.Interfaces;

/// <summary>CRUD для зв'язку «акція — товар» (складений ключ PromotionId + ProductId).</summary>
public interface IPromotionProductDal
{
    PromotionProduct Add(PromotionProduct entity);
    PromotionProduct? GetById(int promotionId, int productId);
    IReadOnlyList<PromotionProduct> GetAll();
    IReadOnlyList<PromotionProduct> GetByPromotion(int promotionId);
    bool Update(PromotionProduct entity);
    bool Delete(int promotionId, int productId);
}
