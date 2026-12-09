using System;
using System.Collections.Generic;
using System.Text;

namespace Validation.Core.Rules
{
    /// <summary>
    /// Represents a validation rule for minimum length of a field.
    /// </summary>
    public class MinLengthRule : IValidationRule<string>, IValidationAttributeFind
    {
        public string AttributeName => "Attributes.Types.MinLengthAttribute";
        public string RuleName { get; } = "Min Length Rule";

        private readonly int _minLength;

        public MinLengthRule(int minLength)
        {
            _minLength = minLength;
        }

        public ValidationResult Validate(string value)
        {
            string minLengthVal = string.Empty;
            minLengthVal += value;
            if (minLengthVal.Length < _minLength)
            {
                return ValidationResult.Failure("Value is too short.");
            }
            return ValidationResult.Success();
        }
    }
}
