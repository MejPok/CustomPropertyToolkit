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
    public class ValueRangeAttribute : ValidationAttribute
    {
        public double Min { get; }
        public double Max { get; }

        public string minProperty { get; }
        public string maxProperty { get; }

        public ValueRangeAttribute(double min, double max)
        {
            Min = min;
            Max = max;
        }

        public ValueRangeAttribute(string min, string max)
        {
            minProperty = min;
            maxProperty = max;
        }
    }
}
