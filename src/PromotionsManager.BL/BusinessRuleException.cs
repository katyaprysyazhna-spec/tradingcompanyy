namespace PromotionsManager.BL;

/// <summary>Порушення бізнес-правила. Текст повідомлення показується користувачу.</summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message)
    {
    }
}
