using Microsoft.EntityFrameworkCore;
using PromotionsManager.DAL.Entities;
using PromotionsManager.DAL.Interfaces;

namespace PromotionsManager.DAL.Ef;

public class PromotionDal : EfCrudDal<Promotion, int>, IPromotionDal
{
    public PromotionDal(PromotionsDbContext db) : base(db)
    {
    }

    protected override int GetKey(Promotion entity) => entity.PromotionId;

    public IReadOnlyList<Promotion> GetByPeriod(DateOnly from, DateOnly to) =>
        Set.AsNoTracking()
            .Where(p => p.StartDate <= to && p.EndDate >= from)
            .OrderBy(p => p.StartDate)
            .ToList();
}
