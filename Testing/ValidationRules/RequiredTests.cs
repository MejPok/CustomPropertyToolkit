using System;
using System.Collections.Generic;
using System.Text;
using Validation.Core.Rules;

namespace Testing.ValidationRules
{
    public class RequiredTests
    {
        [Theory]
        [InlineData("", false)]
        [InlineData(null , false)]
        [InlineData("asdasd", true)]
        [InlineData("1", true)]
        [InlineData("  ", false)]
        [InlineData("  asd", true)]

        public void Required_NullEmptyValues(string value, bool expected)
        {
            var newRule = new RequiredRule();

            bool result = newRule.Validate(value).IsValid;

            Assert.Equal(expected, result);
        }
    }
}
