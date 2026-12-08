using System;
using System.Collections.Generic;
using System.Text;

namespace Testing.ValidationRules
{
    public class EmailRuleTests
    {
        [Theory]
        [InlineData("heh@heh.com", true)]
        [InlineData("not-an-email", false)]
        [InlineData("test-user@domain.com", true)]
        [InlineData("test-", false)]
        [InlineData("", false)]
        [InlineData("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA", false)]

        public void Email_RuleValidation(string value, bool expected)
        {
            var rule = new Validation.Core.Rules.EmailRule();

            var result = rule.Validate(value);

            Assert.Equal(expected, result.IsValid);
        }
    }
}
