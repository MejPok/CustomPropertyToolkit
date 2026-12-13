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
    public class ValueRangeProperty : ValidationAttribute
    {
        public double Min { get; }
        public double Max { get; }


        public ValueRangeProperty(double min, double max)
        {
            Min = min;
            Max = max;
        }

    }
}
