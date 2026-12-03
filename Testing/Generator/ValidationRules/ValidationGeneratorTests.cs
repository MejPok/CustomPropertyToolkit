using Generator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Testing.Generator.ValidationRules
{
    public class ValidationGeneratorTests
    {

        private static AttributeData GetAttributeData(string source)
        {
            var syntaxTree = TestHelper.CreateSyntaxTree(source);
            var compilation = TestHelper.CreateCompilation(syntaxTree);

            var classDeclaration = TestHelper.GetClassDeclaration(syntaxTree);
            var classSymbol = TestHelper.GetClassSymbol(
                compilation, syntaxTree, classDeclaration);

            var field = TestHelper.GetFieldSymbol(classSymbol);

            var attribute = TestHelper.GetAttributeData(field);

            return attribute;
        }


        [Fact]
        public void NoDefaultBehavior_ShouldAllowInvalid()
        {
            // Arrange
            var source = """
        using System;

        [AttributeUsage(AttributeTargets.Field)]
        public class TestAttribute : Attribute { }

        public class TestClass
        {
            [Test]
            public int Value;
        }
        """;

            var attribute = GetAttributeData(source);

            // Act
            var result =
                ValidationGenerator.GenerateInvalidAllowanceCheck(attribute);

            // Assert
            Assert.Equal("//allows invalid values", result);
        }

        [Fact]
        public void DefaultAllowInvalid_ShouldAllowInvalid()
        {
            // Arrange
            var source = """
        using System;
        using Attributes.Validation;
        using Attributes.Types;

        [DefaultValidationBehavior(ValidationBehavior.AllowInvalid)]
        [AttributeUsage(AttributeTargets.Field)]

        public class TestAttribute : Attribute { }


        public class TestClass
        {
            [Test]
            public int Value;
        }
        """;

            var attribute = GetAttributeData(source);

            // Act
            var result =
                ValidationGenerator.GenerateInvalidAllowanceCheck(attribute);

            // Assert
            Assert.Equal("//allows invalid values", result);
        }

        [Fact]
        public void DefaultStrict_ShouldDisallowInvalid()
        {
            // Arrange
            var source = """
        using System;
        using Attributes.Validation;
        using Attributes.Types;


        [DefaultValidationBehavior(ValidationBehavior.Strict)]
        [AttributeUsage(AttributeTargets.Field)]
        public class TestAttribute : Attribute { }

        public class TestClass
        {
            [Test]
            public int Value;
        }
        """;

            var attribute = GetAttributeData(source);

            // Act
            var result =
                ValidationGenerator.GenerateInvalidAllowanceCheck(attribute);

            // Assert
            Assert.Equal("allowSetting = false;", result);
        }

        [Fact]
        public void ExplicitAllowInvalid_ShouldOverrideDefaultStrict()
        {
            // Arrange
            var source = """
        using System;
        using Attributes.Validation;
        using Attributes.Types;

        [DefaultValidationBehavior(ValidationBehavior.Strict)]
        [AttributeUsage(AttributeTargets.Field)]
        public class TestAttribute : Attribute
        {
            public ValidationBehavior Behavior { get; set; }
        }

        public class TestClass
        {
            [Test(Behavior = ValidationBehavior.AllowInvalid)]
            public int Value;
        }
        """;

            var attribute = GetAttributeData(source);

            // Act
            var result =
                ValidationGenerator.GenerateInvalidAllowanceCheck(attribute);

            // Assert
            Assert.Equal("//allows invalid values", result);
        }

        [Fact]
        public void ExplicitStrict_ShouldOverrideDefaultAllowInvalid()
        {
            // Arrange
            var source = """
        using System;
        using Attributes.Validation;
        using Attributes.Types;

        [DefaultValidationBehavior(ValidationBehavior.AllowInvalid)]
        [AttributeUsage(AttributeTargets.Field)]
        public class TestAttribute : Attribute
        {
            public ValidationBehavior Behavior { get; set; }
        }

        public class TestClass
        {
            [Test(Behavior = ValidationBehavior.Strict)]
            public int Value;
        }
        """;

            var attribute = GetAttributeData(source);

            // Act
            var result =
                ValidationGenerator.GenerateInvalidAllowanceCheck(attribute);

            // Assert
            Assert.Equal("allowSetting = false;", result);
        }
    }
}
