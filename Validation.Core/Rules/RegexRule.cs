using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Validation.Core.Rules
{
    /// <summary>
    /// Represents a validation rule that allows custom regex values.
    /// </summary>
    public class RegexRule : IValidationRule<string>, IValidationAttributeFind
    {
        public string RuleName => "Regex Rule";

        public string AttributeName => "";

        public Regex regexCheck { get; }

        public RegexRule(Regex regex)
        {
            this.regexCheck = regex;
        }

        public RegexRule(string regex)
        {
            Regex newRegex = new Regex(regex);
            this.regexCheck = newRegex;
        }

        public ValidationResult Validate(string value)
        {
            if (value == null)
            {
                return ValidationResult.Failure("Value cannot be null.");
            }

            if (regexCheck.IsMatch(value))
            {
                return ValidationResult.Success();
            } else
            {
                return ValidationResult.Failure("Value doesnt match the regex");

            }
        }
    }
}
