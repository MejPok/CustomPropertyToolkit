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


        [Fact]
        public void MaxLength_DoesNotAllowInvalidValue()
        {
            // This is the source code we want to test.
            // The Name property should have a maximum length of 5.
            var source = """
        using Attributes.Validation;
        using Attributes.Types;

        public partial class Person
        {
            [AutoProperty]
            [MaxLength(5)]
            private string _name = "";
        }
        """;

            // Parse our source code into a syntax tree.
            var syntaxTree = TestHelper.CreateSyntaxTree(source);

            // Create a compilation from our source code.
            var compilation = TestHelper.CreateCompilation(syntaxTree);

            // Create and run our source generator.
            GeneratorDriver driver = CSharpGeneratorDriver.Create(new AutoProperty());
            driver = driver.RunGenerators(compilation);

            // Get all generated files and convert them into syntax trees.
            var generatedTrees = driver.GetRunResult().Results
                .SelectMany(r => r.GeneratedSources)
                .Select(s => CSharpSyntaxTree.ParseText(s.SourceText))
                .ToArray();

            // Add generated files to the original compilation.
            compilation = compilation.AddSyntaxTrees(generatedTrees);


            // Make sure compilation succeeded.
            // Compile everything into an assembly stored in memory.
            using var stream = new MemoryStream();

            var emitResult = compilation.Emit(stream);

            // Print compilation errors if something went wrong.
            foreach (var diagnostic in emitResult.Diagnostics)
            {
                Console.WriteLine(diagnostic);
            }

            // Make sure compilation succeeded.
            Assert.True(emitResult.Success);

            // Load the compiled assembly so we can use its classes.
            var assembly = Assembly.Load(stream.ToArray());

            // Create an instance of our dynamically compiled Person class.
            var person = Activator.CreateInstance(assembly.GetType("Person")!)!;

            // Get the generated Name property.
            var property = person.GetType().GetProperty("Name")!;

            // Try assigning a value that exceeds the maximum length.
            property.SetValue(person, "123456");

            // Check that the invalid value was not assigned.
            Assert.NotEqual("123456", property.GetValue(person));
        }

    }
}
