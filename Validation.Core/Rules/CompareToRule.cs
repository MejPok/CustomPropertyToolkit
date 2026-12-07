using Attributes.Types;
using Attributes.Validation;
using System;

namespace Generator.ValidationRules.Rules
{

    public class CompareToRule<T> : IValidationRule<T>, IValidationAttributeFind
         where T : IComparable<T>
    {
        public string RuleName => "Compare To Rule";
        public string AttributeName => "Attributes.Types.CompareToAttribute";

        private readonly Func<T> _otherValue;
        private readonly ComparatorEnum _comparator;

        public CompareToRule(
            Func<T> otherValue,
            ComparatorEnum comparator)
        {
            _otherValue = otherValue;
            _comparator = comparator;
        }


        public ValidationResult Validate(T value)
        {
            int comparison = value.CompareTo(_otherValue());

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
                : ValidationResult.Failure("Comparison validation failed.");
        }
    }
}