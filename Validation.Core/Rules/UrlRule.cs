using System;
using System.Collections.Generic;
using System.Text;

namespace Validation.Core.Rules
{
    public class UrlRule : IValidationRule<string>, IValidationAttributeFind
    {
        public string RuleName => "Url rule";

        public string AttributeName => throw new NotImplementedException();

        public ValidationResult Validate(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return ValidationResult.Failure("URL cannot be empty.");

            if (Uri.TryCreate(value, UriKind.Absolute, out Uri? uri) &&
                (uri.Scheme == Uri.UriSchemeHttp ||
                 uri.Scheme == Uri.UriSchemeHttps))
            {
                return ValidationResult.Success();
            }

            return ValidationResult.Failure("Invalid URL.");
        }
    }
}
