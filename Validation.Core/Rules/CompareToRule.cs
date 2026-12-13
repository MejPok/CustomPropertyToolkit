using System;
using System.Globalization;
using Validation.Core;

namespace Validation.Core.Rules
{
    /// <summary>
    /// Validation rule for comparing values, allows comparation using the ComparatorEnum
    /// </summary>

    public class CompareToRule<T> : IValidationRule<T>, IValidationAttributeFind
         where T : IComparable<T>
    {
        public string RuleName => "Compare To Rule";
        public string AttributeName => "Attributes.Types.CompareToAttribute";

        private readonly Func<object?> _otherValue;
        private readonly ComparatorEnum _comparator;

        public CompareToRule(
            Func<object?> otherValue,
            ComparatorEnum comparator)
        {
            _otherValue = otherValue;
            _comparator = comparator;
        }


        public ValidationResult Validate(T value)
        {
            var otherValue = _otherValue();
            int comparison;

            // Numeric strings must compare by numeric value ("133" < "1233"),
            // not lexicographically (where "133" would be greater).
            if (value is string && otherValue is string &&
                TryCompareAsDecimal(value, otherValue, out var stringNumericComparison))
            {
                comparison = stringNumericComparison;
            }
            else if (otherValue is T sameTypeValue)
            {
                comparison = value.CompareTo(sameTypeValue);
            }
            else if (TryCompareAsDecimal(value, otherValue, out var numericComparison))
            {
                comparison = numericComparison;
            }
            else
            {
                return ValidationResult.Failure(
                    $"Cannot compare '{FormatValue(value)}' ({typeof(T).Name}) with " +
                    $"'{FormatValue(otherValue)}' ({otherValue?.GetType().Name ?? "null"}); " +
                    "the values must be the same type or valid numbers.");
            }

            bool isValid = _comparator switch
            {
                ComparatorEnum.GreaterThan => comparison > 0,
                ComparatorEnum.GreaterThanOrEqualTo => comparison >= 0,
                ComparatorEnum.LessThan => comparison < 0,
                ComparatorEnum.LessThanOrEqualTo => comparison <= 0,
                ComparatorEnum.EqualTo => comparison == 0,
                _ => throw new ArgumentOutOfRangeException()
            };

            return isValid
                ? ValidationResult.Success()
                : ValidationResult.Failure(
                    $"Expected '{FormatValue(value)}' to be {GetOperatorText(_comparator)} " +
                    $"'{FormatValue(otherValue)}'.");
        }

        private static string GetOperatorText(ComparatorEnum comparator) => comparator switch
        {
            ComparatorEnum.GreaterThan => "greater than",
            ComparatorEnum.GreaterThanOrEqualTo => "greater than or equal to",
            ComparatorEnum.LessThan => "less than",
            ComparatorEnum.LessThanOrEqualTo => "less than or equal to",
            ComparatorEnum.EqualTo => "equal to",
            _ => comparator.ToString()
        };

        private static string FormatValue(object? value) =>
            Convert.ToString(value, CultureInfo.InvariantCulture) ?? "null";

        private static bool TryCompareAsDecimal(object? left, object? right, out int comparison)
        {
            comparison = 0;
            if (!TryConvertToDecimal(left, out var leftNumber) ||
                !TryConvertToDecimal(right, out var rightNumber))
                return false;

            comparison = leftNumber.CompareTo(rightNumber);
            return true;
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
    }
}
