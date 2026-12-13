using System;
using System.Collections.Generic;
using System.Text;
using Validation.Core.Rules;

namespace Testing.ValidationRules
{
    public class UrlRuleTests
    {
        [Theory]
        [InlineData("https://google.com", true)]
        [InlineData("http://example.com", true)]
        [InlineData("https://example.com/page?id=123", true)]
        [InlineData("https://sub.example.com", true)]
        [InlineData("http://localhost:8080", true)]

        // Missing scheme
        [InlineData("google.com", false)]
        [InlineData("example.com/page", false)]

        // Invalid URLs
        [InlineData("not-a-url", false)]
        [InlineData("https://", false)]
        [InlineData("http://", false)]
        [InlineData("https://example .com", false)]
        [InlineData("", false)]
        [InlineData(" ", false)]

        // Unsupported protocols
        [InlineData("ftp://example.com", false)]
        [InlineData("file:///C:/test.txt", false)]
        [InlineData("mailto:test@example.com", false)]

        // Null
        [InlineData(null, false)]
        public void UrlRuleCheck(string inputUrl, bool expected)
        {
            var urlRule = new UrlRule();
            var result = urlRule.Validate(inputUrl).IsValid;

            Assert.Equal(expected, result);
        }

    }
}
