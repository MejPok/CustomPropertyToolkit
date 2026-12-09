using System;
using System.Collections.Generic;
using System.Text;

namespace Testing.ValidationRules
{
    public class LengthRuleTests
    {
        [Theory]
        [InlineData("12345", 5, true)]
        [InlineData("1234567890", 10, true)]
        [InlineData("12345678901", 10, false)]
        [InlineData("12345678901asdasdwasdwdsa", 1, false)]
        [InlineData("12345678901asdasdwasdwdsaasdasd", 20, false)]
        [InlineData("asd", 0, false)]
        [InlineData("", 0, true)]


        public void MaxLength_RuleValidation(string value, double length, bool expected)
        {
            var rule = new Validation.Core.Rules.MaxLengthRule((int)length);

            var result = rule.Validate(value);

            Assert.Equal(expected, result.IsValid);
        }

        [Theory]
        [InlineData("12345", 2, true)]
        [InlineData("1234567890", 16, false)]
        [InlineData("12345678901", 1, true)]
        [InlineData("12345678901asdasdwasdwdsa", 1, true)]
        [InlineData("12345678901asdasdwasdwdsaasdasd", 100, false)]
        [InlineData("asd", 0, true)]
        [InlineData("", 0, true)]

        public void MinLength_RuleValidation(string value, double length, bool expected)
        {
            var rule = new Validation.Core.Rules.MinLengthRule((int)length);
            var result = rule.Validate(value);
            Assert.Equal(expected, result.IsValid);
        }
    }
}
