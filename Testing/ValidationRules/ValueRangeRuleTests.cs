using System;
using System.Collections.Generic;
using System.Text;

namespace Testing.ValidationRules
{
    public class ValueRangeRuleTests
    {
        [Theory]
        [InlineData(12, 1, 20, true)]
        [InlineData(5, 1, 10, true)]
        [InlineData(0, 1, 10, false)]
        [InlineData(15, 1, 10, false)]
        public void ValueRange_RuleValidation(double value, double min, double max, bool expected)
        {
            var rule = new Validation.Core.Rules.ValueRangeRule<double>(min, max);

            var result = rule.Validate(value);

            Assert.Equal(expected, result.IsValid);
        }

        [Theory]
        [InlineData(12, 1, 20, true)]
        [InlineData(5, 1, 10, true)]
        [InlineData(0, 1, 10, false)]
        [InlineData(15, 1, 10, false)]
        public void ValueRange_RuleValidation_UsingFunc(double value, double min, double max, bool expected)
        {
            Func<double> minFunc = () => min;
            Func<double> maxFunc = () => max;
            var rule = new Validation.Core.Rules.ValueRangeRule<double>(minFunc, maxFunc);
            var result = rule.Validate(value);
            Assert.Equal(expected, result.IsValid);
        }

        [Fact]
        public void ValueRange_RuleValidation_MinMaxWrongOrder()
        {
            var rule = new Validation.Core.Rules.ValueRangeRule<double>(10, 1); // min > max
            var result = rule.Validate(5);
            Assert.False(result.IsValid);
        }


    }
}
