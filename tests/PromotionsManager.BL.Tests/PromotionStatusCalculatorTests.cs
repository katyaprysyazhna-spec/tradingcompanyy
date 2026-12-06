namespace PromotionsManager.BL.Tests;

[TestFixture]
public class PromotionStatusCalculatorTests
{
    private static readonly DateOnly Today = new(2026, 11, 19);

    [Test]
    public void StartInFuture_IsFuture() =>
        Assert.That(PromotionStatusCalculator.GetStatus(Today.AddDays(1), Today.AddDays(5), Today),
            Is.EqualTo(PromotionStatus.Future));

    [Test]
    public void EndedYesterday_IsPast() =>
        Assert.That(PromotionStatusCalculator.GetStatus(Today.AddDays(-10), Today.AddDays(-1), Today),
            Is.EqualTo(PromotionStatus.Past));

    [Test]
    public void StartsToday_IsActive() =>
        Assert.That(PromotionStatusCalculator.GetStatus(Today, Today.AddDays(5), Today),
            Is.EqualTo(PromotionStatus.Active));

    [Test]
    public void EndsToday_IsActive() =>
        Assert.That(PromotionStatusCalculator.GetStatus(Today.AddDays(-5), Today, Today),
            Is.EqualTo(PromotionStatus.Active));

    [Test]
    public void OneDayToday_IsActive() =>
        Assert.That(PromotionStatusCalculator.GetStatus(Today, Today, Today),
            Is.EqualTo(PromotionStatus.Active));
}
