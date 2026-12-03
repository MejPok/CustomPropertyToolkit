using Attributes.Validation;
using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace Attributes.Types
{
    /// <summary>
    /// This attribute is used to mark a FIELD for numeric-only validation.
    /// </summary>
    [DefaultValidationBehavior(ValidationBehavior.Strict)]

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class NumbersOnlyAttribute : ValidationAttribute
    {
        
    }

    
}
