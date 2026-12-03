using Attributes.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Attributes.Types
{
    [DefaultValidationBehavior(ValidationBehavior.AllowInvalid)]
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class CompareToAttribute : Attribute
    {
        public string OtherProperty { get; }
        public ComparatorEnum Comparator { get; }
        public CompareToAttribute(string otherProperty, ComparatorEnum comparator)
        {
            OtherProperty = otherProperty;
            Comparator = comparator;
        }
    }
}
