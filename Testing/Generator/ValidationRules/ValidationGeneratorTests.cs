using Generator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Testing.Generator.ValidationRules
{
    public class ValidationGeneratorTests
    {

        private static AttributeData GetAttributeData(string source)
        {
            var syntaxTree = CSharpSyntaxTree.ParseText(source);

            var references = ((string)AppContext.GetData(
                "TRUSTED_PLATFORM_ASSEMBLIES")!)
                .Split(Path.PathSeparator)
                .Select(path => MetadataReference.CreateFromFile(path));

            var compilation = CSharpCompilation.Create(
                "TestAssembly",
                new[] { syntaxTree },
                references,
                new CSharpCompilationOptions(
                    OutputKind.DynamicallyLinkedLibrary));

            var classDeclaration = syntaxTree.GetRoot()
                .DescendantNodes()
                .OfType<Microsoft.CodeAnalysis.CSharp.Syntax.ClassDeclarationSyntax>()
                .Last();

            var model = compilation.GetSemanticModel(syntaxTree);
            var classSymbol = model.GetDeclaredSymbol(classDeclaration);

            var field = classSymbol!.GetMembers()
                .OfType<IFieldSymbol>()
                .First();

            var errors = compilation.GetDiagnostics()
    .Where(d => d.Severity == DiagnosticSeverity.Error)
    .ToList();

            Assert.Empty(errors);

            return field.GetAttributes().First();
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
