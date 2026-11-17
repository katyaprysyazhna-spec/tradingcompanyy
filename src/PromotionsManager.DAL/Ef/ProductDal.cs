using Microsoft.EntityFrameworkCore;
using PromotionsManager.DAL.Entities;
using PromotionsManager.DAL.Interfaces;

namespace PromotionsManager.DAL.Ef;

public class ProductDal : EfCrudDal<Product, int>, IProductDal
{
    public ProductDal(PromotionsDbContext db) : base(db)
    {
    }

    protected override int GetKey(Product entity) => entity.ProductId;

    public IReadOnlyList<Product> GetByCategory(int categoryId) =>
        Set.AsNoTracking().Where(p => p.CategoryId == categoryId).ToList();
}
