using System;
using System.Collections.Generic;
using System.Text;

namespace Validation.Core.Rules
{
    /// <summary>
    /// Represents a validation rule for ensuring a string field contains only numeric values.
    /// </summary>
    internal class NumbersOnlyRule : IValidationRule<string>, IValidationAttributeFind
    {
        public string AttributeName => "Attributes.Types.NumbersOnlyAttribute";
        public string RuleName { get; } = "Numbers Only Rule";

        public ValidationResult Validate(string value)
        {
            string isNumberVal = string.Empty;
            isNumberVal += value;
            if (!System.Text.RegularExpressions.Regex.IsMatch(isNumberVal, "^[0-9]*$"))
            {
                return ValidationResult.Failure("Value is not numeric.");
            }
            else
            {
                return ValidationResult.Success();
            }
        }
    }
}
