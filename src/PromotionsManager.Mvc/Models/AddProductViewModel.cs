using System.ComponentModel.DataAnnotations;

namespace PromotionsManager.Mvc.Models;

/// <summary>Поля форми «додати товар до акції».</summary>
public class AddProductViewModel
{
    [Required(ErrorMessage = "Оберіть товар.")]
    [Display(Name = "Товар")]
    public int? ProductId { get; set; }

    [Required(ErrorMessage = "Вкажіть знижку.")]
    [Range(0.01, 90, ErrorMessage = "Знижка має бути більшою за 0 і не більшою за 90 %.")]
    [Display(Name = "Знижка, %")]
    public decimal? DiscountPercent { get; set; }
}
