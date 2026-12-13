namespace Validation.Core.Rules
{
    /// <summary>
    /// Validation rule that validates whether a string is a valid email.
    /// </summary>
    public class EmailRule : IValidationRule<string>, IValidationAttributeFind
    {
        public string AttributeName => "Attributes.Types.EmailAttribute";

        public string RuleName => "Email Rule";

        public ValidationResult Validate(string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                const string pattern =
    @"\A(?=.{1,254}\z)(?=.{1,64}@)[A-Z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[A-Z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[A-Z0-9](?:[A-Z0-9-]{0,61}[A-Z0-9])?\.)+[A-Z]{2,}\z";

                if (!global::System.Text.RegularExpressions.Regex.IsMatch(
                    value.Trim(),
                    pattern,
                    global::System.Text.RegularExpressions.RegexOptions.IgnoreCase,
                    TimeSpan.FromMilliseconds(100)))
                {
                    return ValidationResult.Failure("Not valid email format.");
                }
            }
            else
            {
                return ValidationResult.Failure("Empty email value.");
            }

            return ValidationResult.Success();
        }
    }
}
