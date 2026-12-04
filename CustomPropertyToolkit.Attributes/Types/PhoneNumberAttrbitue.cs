using Attributes.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Attributes.Types
{

    [DefaultValidationBehavior(ValidationBehavior.AllowInvalid)]
    [AttributeUsage(AttributeTargets.Field)]
    public class PhoneNumberAttribute : ValidationAttribute
    {
    }
}
