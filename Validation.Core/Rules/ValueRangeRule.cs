using System;
using System.Text;

namespace Validation.Core.Rules
{
    public class ValueRangeRule<T> : IValidationRule<T>, IValidationAttributeFind
        where T : IComparable<T>
    {
        public string AttributeName => "Attributes.Types.ValueRangeAttribute";

        public string RuleName => "Value Range Rule";

        private T minValue { get; }
        private T maxValue { get; }

        private Func<T>? _minValueRef;
        private Func<T>? _maxValueRef;

        public ValueRangeRule( T minValue, T maxValue)
        {
            this.minValue = minValue;
            this.maxValue = maxValue;
        }

        public ValueRangeRule(Func<T> minValueRef, Func<T> maxValueRef)
        {
            _minValueRef = minValueRef;
            _maxValueRef = maxValueRef;
        }

        public ValidationResult Validate(T value)
        {
            var min = _minValueRef is null ? minValue : _minValueRef();
            var max = _maxValueRef is null ? maxValue : _maxValueRef();

            if (value.CompareTo(min) < 0 || value.CompareTo(max) > 0)
            {
                return ValidationResult.Failure( $"Value is not within the allowed range of {min} to {max}.");
            }

            return ValidationResult.Success();
        }
    }
}