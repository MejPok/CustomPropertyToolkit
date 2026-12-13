using Attributes.Validation;
using System;
using System.Collections.Generic;
using System.Text;
using Validation.Core.Rules;

namespace Attributes.Types
{
    [DefaultValidationBehavior(ValidationBehavior.AllowInvalid)]
    [UseRule(typeof(ValueRangeRule<>))]
    [AttributeUsage(AttributeTargets.Field)]
    [CreateDependencies(0, 1)]
    public class ValueRangePropertiesAttribute : ValidationAttribute
    {
        public string minProperty { get; }
        public string maxProperty { get; } 

        public ValueRangePropertiesAttribute(string minProperty, string maxProperty)
        {
            this.minProperty = minProperty;
            this.maxProperty = maxProperty;
        }

    }
}
