using System;
using System.Collections.Generic;
using System.Text;

namespace Testing.ValidationRules
{
    public class PhoneNumberRuleTests
    {
        [Theory]
        [InlineData("1234567890", true)]
        [InlineData("123-456-7890", true)]
        [InlineData("(123) 456-7890", true)]
        [InlineData("+1 (123) 456-7890", true)]
        [InlineData("123.456.7890", true)]
        [InlineData("123456789012345", false)]
        [InlineData("not-a-phone-number", false)]
        [InlineData("", false)]
        public void PhoneNumber_RuleValidation(string value, bool expected)
        {
            var rule = new Validation.Core.Rules.PhoneNumberRule();

            var result = rule.Validate(value);

            Assert.Equal(expected, result.IsValid);
        }
    }
}
