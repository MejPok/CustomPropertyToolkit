using Generator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Testing.Generator.ValidationRules
{
    public class MaxLengthRuleTests
    {
        [Fact]
        public void MaxLength_GeneratesValidation()
        {
            var source = """
        using Attributes.Validation;
        using Attributes.Types;
        
        public partial class Person
        {
            [AutoProperty]
            [MaxLength(10)]
            private string _name = "";
        }
        """;

            var generatedCode = TestHelper.GetGeneratedCode(source);

            Assert.Contains("10", generatedCode);
        }

    }
}
