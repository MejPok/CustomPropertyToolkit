using Attributes.Validation;
using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using Validation.Core.Rules;

namespace Attributes.Types
{
    /// <summary>
    /// Represents an attribute that defines the maximum length for a field.
    /// </summary>
    [DefaultValidationBehavior(ValidationBehavior.Strict)]
    [UseRule(typeof(MaxLengthRule))]

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class MaxLengthAttribute : ValidationAttribute
    {
        public double MaxLength { get; }


        public MaxLengthAttribute(double MaxLength)
        {
            this.MaxLength = MaxLength;
        }

    }

    
}
