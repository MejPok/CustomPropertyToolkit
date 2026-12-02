using Attributes.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Attributes.Types
{
    [DefaultValidationBehavior(ValidationBehavior.AllowInvalid)]
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class GreaterThanAttribute : Attribute
    {
        public string OtherProperty { get; }
        public GreaterThanAttribute(string otherProperty)
        {
            OtherProperty = otherProperty;
        }
    }
}
