namespace EquipmentRental.BL;

/// <summary>
/// Thrown when an operation breaks a business rule.
/// </summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message) { }
}