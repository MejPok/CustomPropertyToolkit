using System;
using System.Collections.Generic;
using System.Text;
namespace Validation.Core.Rules
{
    public class EmailRule : IValidationRule<string>, IValidationAttributeFind
    {
        public string AttributeName => "Attributes.Types.EmailAttribute";

        public string RuleName => "Email Rule";

        public ValidationResult Validate(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                const string pattern = @"^ [^@\s] +@[^@\s] +\.[^@\s] +$\";
                if (!global::System.Text.RegularExpressions.Regex.IsMatch(value.Trim(), pattern, global::System.Text.RegularExpressions.RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(100)))
                {
                    return ValidationResult.Failure("Not valid email format.");
                } else
                {
                    return ValidationResult.Success();
                }
            } else
            {
                return ValidationResult.Failure("Empty email value.");
            }
        }
    }
}
