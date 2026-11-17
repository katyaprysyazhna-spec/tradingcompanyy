using Microsoft.EntityFrameworkCore;
using PromotionsManager.DAL.Entities;
using PromotionsManager.DAL.Interfaces;

namespace PromotionsManager.DAL.Ef;

public class PromotionProductDal : IPromotionProductDal
{
    private readonly PromotionsDbContext _db;

    public PromotionProductDal(PromotionsDbContext db)
    {
        _db = db;
    }

    public PromotionProduct Add(PromotionProduct entity)
    {
        _db.PromotionProducts.Add(entity);
        Save();
        return entity;
    }

    public PromotionProduct? GetById(int promotionId, int productId) =>
        _db.PromotionProducts.Find(promotionId, productId);

    public IReadOnlyList<PromotionProduct> GetAll() =>
        _db.PromotionProducts.AsNoTracking().ToList();

    public IReadOnlyList<PromotionProduct> GetByPromotion(int promotionId) =>
        _db.PromotionProducts.AsNoTracking().Where(x => x.PromotionId == promotionId).ToList();

    public bool Update(PromotionProduct entity)
    {
        var existing = _db.PromotionProducts.Find(entity.PromotionId, entity.ProductId);
        if (existing is null)
        {
            return false;
        }

        _db.Entry(existing).CurrentValues.SetValues(entity);
        Save();
        return true;
    }

    public bool Delete(int promotionId, int productId)
    {
        var existing = _db.PromotionProducts.Find(promotionId, productId);
        if (existing is null)
        {
            return false;
        }

        _db.PromotionProducts.Remove(existing);
        Save();
        return true;
    }

    private void Save()
    {
        try
        {
            _db.SaveChanges();
        }
        catch
        {
            _db.ChangeTracker.Clear();
            throw;
        }
    }
}
