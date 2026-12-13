using System;
using System.Collections.Generic;
using System.Text;

namespace Validation.Core.Rules
{
    public class RequiredRule : IValidationRule<string>, IValidationAttributeFind
    {
        public string RuleName => "Required Rule";

        public string AttributeName => throw new NotImplementedException();

        public ValidationResult Validate(string value)
        {
            if (string.IsNullOrEmpty(value) || string.IsNullOrWhiteSpace(value))
            {
                return ValidationResult.Failure("This field/property is required");
            }
            else
            {
                return ValidationResult.Success();
            }
        }
    }
}
