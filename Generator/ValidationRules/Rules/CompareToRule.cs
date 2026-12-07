using Attributes.Types;
using Attributes.Validation;
using Generator.ValidationRules;

public class CompareToRule<T> : IValidationRule<T>
    where T : IComparable<T>
{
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