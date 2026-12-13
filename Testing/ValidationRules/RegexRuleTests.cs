using System;
using System.Collections.Generic;
using System.Text;
using Validation.Core.Rules;

namespace Testing.ValidationRules
{
    public class RegexRuleTests
    {
        [Theory]
        [InlineData(@"^[A-Z]+$", "HELLO", true)]
        [InlineData(@"^[A-Z]+$", "Hello", false)]
        [InlineData(@"^[A-Z]+$", "hello", false)]

        [InlineData(@"^[0-9]+$", "12345", true)]
        [InlineData(@"^[0-9]+$", "123a45", false)]
        [InlineData(@"^[0-9]+$", "", false)]

        [InlineData(@"^\d{3}$", "123", true)]
        [InlineData(@"^\d{3}$", "12", false)]
        [InlineData(@"^\d{3}$", "1234", false)]

        [InlineData(@"^[a-zA-Z0-9_]+$", "user_123", true)]
        [InlineData(@"^[a-zA-Z0-9_]+$", "user-name", false)]
        [InlineData(@"^[a-zA-Z0-9_]+$", "user name", false)]

        [InlineData(@"^$", "", true)]
        [InlineData(@"^.+$", "", false)]
        public void RegexRuleTest_BasicRegexBehaviour(string regexExpression, string testedValue ,bool expectedResult)
        {
            var regexRule = new RegexRule(regexExpression);

            bool result = regexRule.Validate(testedValue).IsValid;

            Assert.Equal(expectedResult, result);
        }
        [Theory]
        [InlineData("[")]
        [InlineData("(")]
        [InlineData("*abc")]
        [InlineData(@"\")]
        public void RegexRuleTest_InvalidRegexExpression_ThrowsException(string regexExpression)
        {
            Assert.Throws<System.Text.RegularExpressions.RegexParseException>(() => new RegexRule(regexExpression));
        }

        [Fact]
        public void RegexRuleTest_NullValue_ReturnsInvalid()
        {
            var regexRule = new RegexRule(@"^[0-9]+$");

            var result = regexRule.Validate(null!);

            Assert.False(result.IsValid);
        }
    }
}
