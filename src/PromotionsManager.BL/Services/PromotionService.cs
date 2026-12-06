using PromotionsManager.BL.Models;
using PromotionsManager.DAL.Entities;
using PromotionsManager.DAL.Interfaces;

namespace PromotionsManager.BL.Services;

public sealed class PromotionService : IPromotionService
{
    public const int MaxNameLength = 100;
    public const int MaxDescriptionLength = 500;
    public const decimal MaxDiscountPercent = 90m;

    private readonly IPromotionDal _promotions;
    private readonly IPromotionProductDal _links;
    private readonly IProductDal _products;
    private readonly ICategoryDal _categories;
    private readonly IUserSession _session;
    private readonly TimeProvider _time;

    public PromotionService(
        IPromotionDal promotions,
        IPromotionProductDal links,
        IProductDal products,
        ICategoryDal categories,
        IUserSession session,
        TimeProvider time)
    {
        _promotions = promotions;
        _links = links;
        _products = products;
        _categories = categories;
        _session = session;
        _time = time;
    }

    private DateOnly Today => DateOnly.FromDateTime(_time.GetLocalNow().DateTime);

    public IReadOnlyList<PromotionInfo> GetPromotions(PromotionStatus? status = null)
    {
        EnsureManager();

        return _promotions.GetAll()
            .Select(ToInfo)
            .Where(p => status is null || p.Status == status)
            .OrderByDescending(p => p.StartDate)
            .ThenBy(p => p.Name)
            .ToList();
    }

    public PromotionInfo GetPromotion(int promotionId)
    {
        EnsureManager();
        return ToInfo(FindPromotion(promotionId));
    }

    public PromotionInfo CreatePromotion(string name, string? description, DateOnly startDate, DateOnly endDate)
    {
        EnsureManager();
        ValidateData(name, description, startDate, endDate);

        var promotion = new Promotion
        {
            Name = name.Trim(),
            Description = CleanDescription(description),
            StartDate = startDate,
            EndDate = endDate,
            CreatedByUserId = _session.CurrentUser!.UserId
        };

        return ToInfo(_promotions.Add(promotion));
    }

    public PromotionInfo UpdatePromotion(int promotionId, string name, string? description, DateOnly startDate, DateOnly endDate)
    {
        EnsureManager();
        var existing = FindEditablePromotion(promotionId);
        ValidateData(name, description, startDate, endDate);

        var updated = new Promotion
        {
            PromotionId = existing.PromotionId,
            Name = name.Trim(),
            Description = CleanDescription(description),
            StartDate = startDate,
            EndDate = endDate,
            CreatedByUserId = existing.CreatedByUserId
        };

        if (!_promotions.Update(updated))
        {
            throw new BusinessRuleException("Акцію не знайдено — можливо, її вже видалили.");
        }

        return ToInfo(updated);
    }

    public IReadOnlyList<PromotionProductInfo> GetPromotionProducts(int promotionId)
    {
        EnsureManager();
        FindPromotion(promotionId);

        var result = new List<PromotionProductInfo>();
        foreach (var link in _links.GetByPromotion(promotionId))
        {
            var product = _products.GetById(link.ProductId);
            if (product is null)
            {
                continue;
            }

            result.Add(new PromotionProductInfo(product.ProductId, product.Name, product.SalePrice, link.DiscountPercent));
        }

        return result.OrderBy(p => p.ProductName).ToList();
    }

    public IReadOnlyList<ProductInfo> GetAvailableProducts(int promotionId)
    {
        EnsureManager();
        FindPromotion(promotionId);

        var usedIds = _links.GetByPromotion(promotionId).Select(l => l.ProductId).ToHashSet();
        var categories = _categories.GetAll().ToDictionary(c => c.CategoryId, c => c.Name);

        return _products.GetAll()
            .Where(p => !p.IsBlocked && !usedIds.Contains(p.ProductId))
            .Select(p => new ProductInfo(
                p.ProductId,
                p.Name,
                categories.TryGetValue(p.CategoryId, out var categoryName) ? categoryName : "—",
                p.SalePrice))
            .OrderBy(p => p.Name)
            .ToList();
    }

    public void AddProduct(int promotionId, int productId, decimal discountPercent)
    {
        EnsureManager();
        FindEditablePromotion(promotionId);

        if (discountPercent <= 0 || discountPercent > MaxDiscountPercent)
        {
            throw new BusinessRuleException($"Знижка має бути більшою за 0 і не більшою за {MaxDiscountPercent:0} %.");
        }

        var product = _products.GetById(productId)
                      ?? throw new BusinessRuleException("Товар не знайдено.");

        if (product.IsBlocked)
        {
            throw new BusinessRuleException("Заблокований товар не можна додати до акції.");
        }

        if (_links.GetById(promotionId, productId) is not null)
        {
            throw new BusinessRuleException("Цей товар уже є в акції.");
        }

        _links.Add(new PromotionProduct
        {
            PromotionId = promotionId,
            ProductId = productId,
            DiscountPercent = Math.Round(discountPercent, 2)
        });
    }

    public void RemoveProduct(int promotionId, int productId)
    {
        EnsureManager();
        FindEditablePromotion(promotionId);

        if (!_links.Delete(promotionId, productId))
        {
            throw new BusinessRuleException("Цього товару немає в акції.");
        }
    }

    private void EnsureManager()
    {
        if (!_session.IsAuthenticated)
        {
            throw new BusinessRuleException("Спершу увійдіть у систему.");
        }

        if (!_session.IsInRole(RoleIds.PromotionManager))
        {
            throw new BusinessRuleException("Недостатньо прав: ця дія доступна лише менеджеру акцій.");
        }
    }

    private Promotion FindPromotion(int promotionId) =>
        _promotions.GetById(promotionId) ?? throw new BusinessRuleException("Акцію не знайдено.");

    private Promotion FindEditablePromotion(int promotionId)
    {
        var promotion = FindPromotion(promotionId);
        var status = PromotionStatusCalculator.GetStatus(promotion.StartDate, promotion.EndDate, Today);
        if (status != PromotionStatus.Future)
        {
            throw new BusinessRuleException(
                "Змінювати можна лише майбутню акцію. Ця акція вже розпочалась або завершилась.");
        }

        return promotion;
    }

    private void ValidateData(string name, string? description, DateOnly startDate, DateOnly endDate)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new BusinessRuleException("Назва акції обов'язкова.");
        }

        if (name.Trim().Length > MaxNameLength)
        {
            throw new BusinessRuleException($"Назва акції не може бути довшою за {MaxNameLength} символів.");
        }

        if (description is not null && description.Trim().Length > MaxDescriptionLength)
        {
            throw new BusinessRuleException($"Опис не може бути довшим за {MaxDescriptionLength} символів.");
        }

        if (endDate < startDate)
        {
            throw new BusinessRuleException("Дата завершення не може бути раніше за дату початку.");
        }

        if (startDate < Today)
        {
            throw new BusinessRuleException("Дата початку не може бути в минулому.");
        }
    }

    private static string? CleanDescription(string? description) =>
        string.IsNullOrWhiteSpace(description) ? null : description.Trim();

    private PromotionInfo ToInfo(Promotion p) => new(
        p.PromotionId,
        p.Name,
        p.Description,
        p.StartDate,
        p.EndDate,
        PromotionStatusCalculator.GetStatus(p.StartDate, p.EndDate, Today),
        _links.GetByPromotion(p.PromotionId).Count);
}
