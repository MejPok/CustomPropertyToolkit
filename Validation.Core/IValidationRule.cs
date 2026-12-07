namespace Validation.Core.Rules
{
    /// <summary>
    /// Interface for defining validation rules. Each rule must specify the attribute it applies to and implement the Generate method to produce the necessary validation code.
    /// </summary>
    public interface IValidationRule<T>
    {
        public ValidationResult Validate(T value);
    }
}
