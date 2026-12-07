using Attributes.Validation;
using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Text;

namespace Generator.ValidationRules
{
    /// <summary>
    /// Interface for defining validation rules. Each rule must specify the attribute it applies to and implement the Generate method to produce the necessary validation code.
    /// </summary>
    public interface IValidationRule<T>
    {
        public string RuleName { get; }

        public ValidationResult Validate(T value);
    }
}
