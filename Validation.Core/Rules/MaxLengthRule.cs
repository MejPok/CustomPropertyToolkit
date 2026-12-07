using Attributes.Validation;
using Generator.ValidationRules;
using System.Text;

namespace Generator.ValidationRules.Rules
{
    /// <summary>
    /// Represents a validation rule for maximum length of a field.
    /// </summary>
    public class MaxLengthRule : IValidationRule<string>, IValidationAttributeFind
    {
        public string AttributeName => "Attributes.Types.MaxLengthAttribute";
        public string RuleName { get; } = "Max Length Rule";

        private readonly int _maxLength;

        public MaxLengthRule(int maxLength)
        {
            _maxLength = maxLength;
        }

        public ValidationResult Validate(string value)
        {
            string maxLengthVal = string.Empty;
            maxLengthVal += value;
            if (maxLengthVal.Length > _maxLength)
            {
                return ValidationResult.Failure("Value is too long.");
            }
            return ValidationResult.Success();
        }
    }
}
