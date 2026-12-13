using Attributes.Validation;
using System;
using System.Collections.Generic;
using System.Text;
using Validation.Core.Rules;

namespace Attributes.Types
{
    [DefaultValidationBehavior(ValidationBehavior.AllowInvalid)]
    [UseRule(typeof(UrlRule))]
    [AttributeUsage(AttributeTargets.Field)]
    public class UrlAttribute : ValidationAttribute
    {

    }
}
