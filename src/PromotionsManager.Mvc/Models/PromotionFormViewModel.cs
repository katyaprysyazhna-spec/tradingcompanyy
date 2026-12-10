using System.ComponentModel.DataAnnotations;

namespace PromotionsManager.Mvc.Models;

/// <summary>Форма створення / редагування акції.</summary>
public class PromotionFormViewModel : IValidatableObject
{
    public int PromotionId { get; set; }

    [Required(ErrorMessage = "Вкажіть назву акції.")]
    [StringLength(100, ErrorMessage = "Назва не може бути довшою за 100 символів.")]
    [Display(Name = "Назва")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Опис не може бути довшим за 500 символів.")]
    [Display(Name = "Опис")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Вкажіть дату початку.")]
    [DataType(DataType.Date)]
    [Display(Name = "Дата початку")]
    public DateOnly? StartDate { get; set; }

    [Required(ErrorMessage = "Вкажіть дату завершення.")]
    [DataType(DataType.Date)]
    [Display(Name = "Дата завершення")]
    public DateOnly? EndDate { get; set; }

    public bool IsEdit => PromotionId > 0;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate is not null && EndDate is not null && EndDate < StartDate)
        {
            yield return new ValidationResult(
                "Дата завершення не може бути раніше за дату початку.",
                new[] { nameof(EndDate) });
        }
    }
}
