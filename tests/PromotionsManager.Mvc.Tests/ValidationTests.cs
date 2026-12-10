using System.ComponentModel.DataAnnotations;
using PromotionsManager.Mvc.Models;

namespace PromotionsManager.Mvc.Tests;

[TestFixture]
public class ValidationTests
{
    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }

    private static PromotionFormViewModel ValidForm() => new()
    {
        Name = "Акція",
        Description = "Опис",
        StartDate = new DateOnly(2026, 12, 20),
        EndDate = new DateOnly(2026, 12, 31)
    };

    [Test]
    public void PromotionForm_Valid_HasNoErrors() => Assert.That(Validate(ValidForm()), Is.Empty);

    [TestCase("")]
    [TestCase("   ")]
    public void PromotionForm_EmptyName_IsInvalid(string name)
    {
        var form = ValidForm();
        form.Name = name;

        Assert.That(Validate(form).SelectMany(r => r.MemberNames), Does.Contain(nameof(PromotionFormViewModel.Name)));
    }

    [Test]
    public void PromotionForm_NameLongerThan100_IsInvalid()
    {
        var form = ValidForm();
        form.Name = new string('а', 101);

        Assert.That(Validate(form).SelectMany(r => r.MemberNames), Does.Contain(nameof(PromotionFormViewModel.Name)));
    }

    [Test]
    public void PromotionForm_DescriptionLongerThan500_IsInvalid()
    {
        var form = ValidForm();
        form.Description = new string('а', 501);

        Assert.That(Validate(form).SelectMany(r => r.MemberNames), Does.Contain(nameof(PromotionFormViewModel.Description)));
    }

    [Test]
    public void PromotionForm_MissingDates_AreInvalid()
    {
        var form = ValidForm();
        form.StartDate = null;
        form.EndDate = null;

        var members = Validate(form).SelectMany(r => r.MemberNames).ToList();

        Assert.Multiple(() =>
        {
            Assert.That(members, Does.Contain(nameof(PromotionFormViewModel.StartDate)));
            Assert.That(members, Does.Contain(nameof(PromotionFormViewModel.EndDate)));
        });
    }

    [Test]
    public void PromotionForm_EndBeforeStart_IsInvalid()
    {
        var form = ValidForm();
        form.EndDate = new DateOnly(2026, 12, 1);

        var errors = Validate(form);

        Assert.Multiple(() =>
        {
            Assert.That(errors, Has.Count.EqualTo(1));
            Assert.That(errors[0].MemberNames, Does.Contain(nameof(PromotionFormViewModel.EndDate)));
        });
    }

    [TestCase(0.01)]
    [TestCase(15)]
    [TestCase(90)]
    public void AddProduct_DiscountInRange_IsValid(double discount)
    {
        var form = new AddProductViewModel { ProductId = 1, DiscountPercent = (decimal)discount };

        Assert.That(Validate(form), Is.Empty);
    }

    [TestCase(0)]
    [TestCase(-5)]
    [TestCase(90.5)]
    [TestCase(150)]
    public void AddProduct_DiscountOutOfRange_IsInvalid(double discount)
    {
        var form = new AddProductViewModel { ProductId = 1, DiscountPercent = (decimal)discount };

        Assert.That(Validate(form).SelectMany(r => r.MemberNames), Does.Contain(nameof(AddProductViewModel.DiscountPercent)));
    }

    [Test]
    public void AddProduct_MissingFields_AreInvalid()
    {
        var members = Validate(new AddProductViewModel()).SelectMany(r => r.MemberNames).ToList();

        Assert.Multiple(() =>
        {
            Assert.That(members, Does.Contain(nameof(AddProductViewModel.ProductId)));
            Assert.That(members, Does.Contain(nameof(AddProductViewModel.DiscountPercent)));
        });
    }

    [Test]
    public void Login_EmptyFields_AreInvalid()
    {
        var members = Validate(new LoginViewModel()).SelectMany(r => r.MemberNames).ToList();

        Assert.Multiple(() =>
        {
            Assert.That(members, Does.Contain(nameof(LoginViewModel.Login)));
            Assert.That(members, Does.Contain(nameof(LoginViewModel.Password)));
        });
    }
}
