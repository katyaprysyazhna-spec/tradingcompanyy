using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PromotionsManager.BL;
using PromotionsManager.BL.Services;
using PromotionsManager.Mvc.Infrastructure;
using PromotionsManager.Mvc.Models;

namespace PromotionsManager.Mvc.Controllers;

/// <summary>Усі функції ролі «Менеджер акцій». Доступ — лише за політикою <see cref="AuthorizationPolicies.PromotionManager"/>.</summary>
[Authorize(Policy = AuthorizationPolicies.PromotionManager)]
public class PromotionsController : Controller
{
    private const string SuccessKey = "Success";
    private const string ErrorKey = "Error";

    private readonly IPromotionService _service;
    private readonly IMapper _mapper;
    private readonly TimeProvider _time;

    public PromotionsController(IPromotionService service, IMapper mapper, TimeProvider time)
    {
        _service = service;
        _mapper = mapper;
        _time = time;
    }

    // ----- список із фільтром за статусом -----

    [HttpGet]
    public IActionResult Index(PromotionStatus? status)
    {
        var model = new PromotionsIndexViewModel
        {
            Status = status,
            Items = _mapper.Map<List<PromotionListItemViewModel>>(_service.GetPromotions(status))
        };

        return View(model);
    }

    // ----- створення -----

    [HttpGet]
    public IActionResult Create()
    {
        var today = DateOnly.FromDateTime(_time.GetLocalNow().DateTime);
        return View(new PromotionFormViewModel { StartDate = today, EndDate = today.AddDays(7) });
    }

    [HttpPost]
    public IActionResult Create(PromotionFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var created = _service.CreatePromotion(
                model.Name, model.Description, model.StartDate!.Value, model.EndDate!.Value);

            TempData[SuccessKey] = $"Акцію «{created.Name}» створено. Тепер додайте до неї товари.";
            return RedirectToAction(nameof(Products), new { id = created.PromotionId });
        }
        catch (BusinessRuleException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    // ----- редагування (лише майбутня акція) -----

    [HttpGet]
    public IActionResult Edit(int id)
    {
        try
        {
            var promotion = _service.GetPromotion(id);
            if (!promotion.CanEdit)
            {
                TempData[ErrorKey] = "Редагувати можна лише майбутню акцію.";
                return RedirectToAction(nameof(Index));
            }

            return View(_mapper.Map<PromotionFormViewModel>(promotion));
        }
        catch (BusinessRuleException ex)
        {
            TempData[ErrorKey] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    public IActionResult Edit(int id, PromotionFormViewModel model)
    {
        model.PromotionId = id;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var updated = _service.UpdatePromotion(
                id, model.Name, model.Description, model.StartDate!.Value, model.EndDate!.Value);

            TempData[SuccessKey] = $"Зміни до акції «{updated.Name}» збережено.";
            return RedirectToAction(nameof(Index));
        }
        catch (BusinessRuleException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    // ----- товари акції -----

    [HttpGet]
    public IActionResult Products(int id)
    {
        try
        {
            return View(BuildProductsPage(id, new AddProductViewModel()));
        }
        catch (BusinessRuleException ex)
        {
            TempData[ErrorKey] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    public IActionResult AddProduct(int id, AddProductViewModel form)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(nameof(Products), BuildProductsPage(id, form));
            }

            _service.AddProduct(id, form.ProductId!.Value, form.DiscountPercent!.Value);

            TempData[SuccessKey] = "Товар додано до акції.";
            return RedirectToAction(nameof(Products), new { id });
        }
        catch (BusinessRuleException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return RenderProductsWithError(id, form);
        }
    }

    [HttpPost]
    public IActionResult RemoveProduct(int id, int productId)
    {
        try
        {
            _service.RemoveProduct(id, productId);
            TempData[SuccessKey] = "Товар вилучено з акції.";
        }
        catch (BusinessRuleException ex)
        {
            TempData[ErrorKey] = ex.Message;
        }

        return RedirectToAction(nameof(Products), new { id });
    }

    private PromotionProductsPageViewModel BuildProductsPage(int promotionId, AddProductViewModel form)
    {
        var promotion = _service.GetPromotion(promotionId);

        return new PromotionProductsPageViewModel
        {
            Promotion = _mapper.Map<PromotionListItemViewModel>(promotion),
            Products = _mapper.Map<List<PromotionProductViewModel>>(_service.GetPromotionProducts(promotionId)),
            AvailableProducts = promotion.CanEdit
                ? _mapper.Map<List<ProductOptionViewModel>>(_service.GetAvailableProducts(promotionId))
                : new List<ProductOptionViewModel>(),
            AddProduct = form
        };
    }

    private IActionResult RenderProductsWithError(int promotionId, AddProductViewModel form)
    {
        try
        {
            return View(nameof(Products), BuildProductsPage(promotionId, form));
        }
        catch (BusinessRuleException ex)
        {
            // акції вже немає — повертаємося до списку
            TempData[ErrorKey] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}
