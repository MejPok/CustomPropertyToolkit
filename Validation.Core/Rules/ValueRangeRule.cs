using System;
using System.Text;
using System.Globalization;

namespace Validation.Core.Rules
{
    /// <summary>
    /// Represents a validation rule that cheks whether a value is between two other values.
    /// </summary>
    public class ValueRangeRule<T> : IValidationRule<T>, IValidationAttributeFind
        where T : IComparable<T>
    {
        public string AttributeName => "Attributes.Types.ValueRangeAttribute";

        public string RuleName => "Value Range Rule";

        private T minValue { get; }
        private T maxValue { get; }

        private Func<object?>? _minValueRef;
        private Func<object?>? _maxValueRef;

        public ValueRangeRule( T minValue, T maxValue)
        {
            this.minValue = minValue;
            this.maxValue = maxValue;
        }

        public ValueRangeRule(Func<object?> minValueRef, Func<object?> maxValueRef)
        {
            _minValueRef = minValueRef;
            _maxValueRef = maxValueRef;
        }

        public ValidationResult Validate(T value)
        {
            var min = _minValueRef is null ? (object?)minValue : _minValueRef();
            var max = _maxValueRef is null ? (object?)maxValue : _maxValueRef();

            if (!TryCompare(value, min, out var minComparison) ||
                !TryCompare(value, max, out var maxComparison))
            {
                return ValidationResult.Failure(
                    $"Cannot compare value '{Format(value)}' with range bounds '{Format(min)}' and '{Format(max)}'. " +
                    "Values must be comparable values of the same type or valid numbers.");
            }

            if (minComparison < 0 || maxComparison > 0)
            {
                return ValidationResult.Failure(
                    $"Expected '{Format(value)}' to be between '{Format(min)}' and '{Format(max)}'.");
            }

            return ValidationResult.Success();
        }

        private static bool TryCompare(object? left, object? right, out int comparison)
        {
            if (left is string && right is string &&
                TryConvertToDecimal(left, out var leftNumber) &&
                TryConvertToDecimal(right, out var rightNumber))
            {
                comparison = leftNumber.CompareTo(rightNumber);
                return true;
            }

            if (left is T leftTyped && right is T rightTyped)
            {
                comparison = leftTyped.CompareTo(rightTyped);
                return true;
            }

            if (TryConvertToDecimal(left, out leftNumber) && TryConvertToDecimal(right, out rightNumber))
            {
                comparison = leftNumber.CompareTo(rightNumber);
                return true;
            }

            comparison = 0;
            return false;
        }

        private static bool TryConvertToDecimal(object? value, out decimal result)
        {
            if (value is string text)
                return decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out result);

            if (value is IConvertible convertible)
            {
                try
                {
                    result = convertible.ToDecimal(CultureInfo.InvariantCulture);
                    return true;
                }
                catch (Exception ex) when (ex is FormatException || ex is InvalidCastException || ex is OverflowException)
                {
                    // This type cannot be represented as a decimal.
                }
            }

            result = 0;
            return false;
        }

        private static string Format(object? value) =>
            Convert.ToString(value, CultureInfo.InvariantCulture) ?? "null";
    }
}
