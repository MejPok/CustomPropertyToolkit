using System;
using System.Collections.Generic;
using System.Text;

namespace Attributes.Validation
{
    /// <summary>
    /// Represents the result of a validation operation. It indicates whether the validation was successful and provides an error message if it was not.
    /// </summary>
    public class ValidationResult
    {
        public bool IsValid { get; }
        public string? ErrorMessage { get; }

        private ValidationResult(bool isValid, string? errorMessage)
        {
            IsValid = isValid;
            ErrorMessage = errorMessage;
        }

        public static ValidationResult Success()
            => new(true, null);

        public static ValidationResult Failure(string error)
            => new(false, error);
    }
}
