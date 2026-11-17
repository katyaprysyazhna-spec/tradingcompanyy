using PromotionsManager.DAL.Entities;

namespace PromotionsManager.DAL.Interfaces;

public interface IPromotionDal : ICrudDal<Promotion, int>
{
    /// <summary>Акції, період дії яких перетинається з [from; to].</summary>
    IReadOnlyList<Promotion> GetByPeriod(DateOnly from, DateOnly to);
}
