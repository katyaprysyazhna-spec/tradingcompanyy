using System.ComponentModel.DataAnnotations;

namespace PromotionsManager.Mvc.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Введіть логін.")]
    [StringLength(50, ErrorMessage = "Логін не може бути довшим за 50 символів.")]
    [Display(Name = "Логін")]
    public string Login { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть пароль.")]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Запам'ятати мене")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}
