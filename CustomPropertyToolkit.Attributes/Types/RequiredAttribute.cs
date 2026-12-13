using Attributes.Validation;
using System;
using System.Collections.Generic;
using System.Text;
using Validation.Core.Rules;

namespace Attributes.Types
{
    [DefaultValidationBehavior(ValidationBehavior.AllowInvalid)]
    [UseRule(typeof(RequiredRule))]
    [AttributeUsage(AttributeTargets.Field)]
    public class RequiredAttribute : ValidationAttribute
    {

    }
}
