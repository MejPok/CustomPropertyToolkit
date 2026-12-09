using Attributes.Validation;
using System;
using System.Collections.Generic;
using System.Text;
using Validation.Core.Rules;

namespace Attributes.Types
{
    /// <summary>
    /// Represents an attribute that defines the minimum length for a field.
    /// </summary>
    [DefaultValidationBehavior(ValidationBehavior.Strict)]
    [UseRule(typeof(MinLengthRule))]

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class MinLengthAttribute : ValidationAttribute
    {
        public double MinLength { get; }

        public MinLengthAttribute(double MinLength)
        {
            this.MinLength = MinLength;
        }

    }
}
