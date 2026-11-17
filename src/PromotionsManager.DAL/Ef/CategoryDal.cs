using PromotionsManager.DAL.Entities;
using PromotionsManager.DAL.Interfaces;

namespace PromotionsManager.DAL.Ef;

public class CategoryDal : EfCrudDal<Category, int>, ICategoryDal
{
    public CategoryDal(PromotionsDbContext db) : base(db)
    {
    }

    protected override int GetKey(Category entity) => entity.CategoryId;
}
