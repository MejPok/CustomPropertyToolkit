using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Validation.Core;

namespace Validation.Core
{
    /// <summary>
    /// Packs validation rules and results together. It allows for the execution of a set of validation rules and returns a collection of validation results.
    /// </summary>
    public class ValidationRuleSet<T>
    {
        public bool IsValid { get; set; }
        public ObservableCollection<ValidationResult> ErrorMessages { get; } = new ObservableCollection<ValidationResult>();
        public ObservableCollection<IValidationRule<T>> ValidationRules { get; } = new ObservableCollection<IValidationRule<T>>();

        public ValidationRuleSet()
        {
            IsValid = true;
        }

        public ValidationRuleSet(IEnumerable<IValidationRule<T>> validationRules)
        {
            ValidationRules = new ObservableCollection<IValidationRule<T>>(validationRules);
            IsValid = true;
        }

        public ValidationRuleSet(IEnumerable<IValidationRule<T>> validationRules, IEnumerable<ValidationResult> errorMessages)
        {
            ValidationRules = new ObservableCollection<IValidationRule<T>>(validationRules);
            ErrorMessages = new ObservableCollection<ValidationResult>(errorMessages);
            IsValid = errorMessages == null || errorMessages.Count() == 0;
        }

        public void AddValidationRule(IValidationRule<T> validationRule)
        {
            ValidationRules.Add(validationRule);
        }

        /// <param name="value">The value to validate.</param>
        /// <returns>true if the value passes all validation rules; otherwise, false.</returns>
        public bool Validate(T value)
        {
            ErrorMessages.Clear();
            foreach (var rule in ValidationRules)
            {
                var result = rule.Validate(value);
                if (!result.IsValid)
                {
                    ErrorMessages.Add(result);
                }
            }
            IsValid = ErrorMessages.Count == 0;
            return IsValid;
        }


    }
}
