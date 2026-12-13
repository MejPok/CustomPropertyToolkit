using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Validation.Core.Rules
{
    /// <summary>
    /// Represents a validation rule that validates whether string is a valid phone number.
    /// </summary>
    public class PhoneNumberRule : IValidationRule<string>, IValidationAttributeFind
    {
        public string AttributeName => "Attributes.Types.PhoneNumberAttribute";

        public string RuleName => "Phone Number Rule";

        public ValidationResult Validate(string value)
        {
            Regex validatePhoneNumberRegex = new Regex(
    @"^\+?(?:\d{1,3}[ -])?(?:\(\d{2,4}\)|\d{2,4})[ -]\d{2,4}[ -]\d{2,4}$");
            if (!validatePhoneNumberRegex.IsMatch(value))
            {
                return ValidationResult.Failure("Not a valid phone number.");
            }
            else
            {
                return ValidationResult.Success();
            }
        }
    }
}
