namespace Attributes.Validation
{
    /// <summary>
    /// Defines the validation behavior for a field. Strict means that invalid values will not be accepted, while AllowInvalid means that invalid values will be accepted but may trigger warnings or other actions.
    /// </summary>
    public enum ValidationBehavior
    {
        Strict,
        AllowInvalid
    }
}
