using Attributes.Validation;
using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace Attributes.Types
{
    /// <summary>
    /// Represents an attribute that defines the maximum length for a field.
    /// </summary>
    [DefaultValidationBehavior(ValidationBehavior.Strict)]

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class MaxLengthAttribute : ValidationAttribute
    {
        public double Length { get; }


        public MaxLengthAttribute(double Length)
        {
            this.Length = Length;
        }

    }

    
}
