using PromotionsManager.DAL.Entities;

namespace PromotionsManager.DAL.Interfaces;

public interface IProductDal : ICrudDal<Product, int>
{
    IReadOnlyList<Product> GetByCategory(int categoryId);
}
