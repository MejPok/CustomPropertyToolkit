using Generator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Text;

namespace Testing.Generator
{
    public class TestHelper
    {
        public static string GetGeneratedCode(string source)
        {
            var syntaxTree = CreateSyntaxTree(source);
            var compilation = CreateCompilation(syntaxTree);

            GeneratorDriver driver = CSharpGeneratorDriver.Create(
                new AutoProperty());

            driver = driver.RunGenerators(compilation);

            return driver.GetRunResult()
                .Results
                .SelectMany(r => r.GeneratedSources)
                .First()
                .SourceText.ToString();
        }
        public static SyntaxTree CreateSyntaxTree(string source)
        {
            return CSharpSyntaxTree.ParseText(source);
        }

        private static IEnumerable<MetadataReference> CreateReferences()
        {
            var references = ((string)AppContext.GetData(
                "TRUSTED_PLATFORM_ASSEMBLIES")!)
                .Split(Path.PathSeparator)
                .Select(path => MetadataReference.CreateFromFile(path))
                .ToList();

            // Add references to your own projects.
            references.Add(MetadataReference.CreateFromFile(
                typeof(Attributes.Types.AutoProperty).Assembly.Location));

            return references;
        }

        public static CSharpCompilation CreateCompilation(
            SyntaxTree syntaxTree,
            IEnumerable<MetadataReference>? references = null)
        {
            return CSharpCompilation.Create(
                "TestAssembly",
                new[] { syntaxTree },
                references ?? CreateReferences(),
                new CSharpCompilationOptions(
                    OutputKind.DynamicallyLinkedLibrary));
        }

        public static ClassDeclarationSyntax GetClassDeclaration(
            SyntaxTree syntaxTree)
        {
            return syntaxTree.GetRoot()
                .DescendantNodes()
                .OfType<ClassDeclarationSyntax>()
                .Last();
        }

        public static INamedTypeSymbol GetClassSymbol(
            CSharpCompilation compilation,
            SyntaxTree syntaxTree,
            ClassDeclarationSyntax classDeclaration)
        {
            var model = compilation.GetSemanticModel(syntaxTree);

            return model.GetDeclaredSymbol(classDeclaration)!;
        }

        public static IFieldSymbol GetFieldSymbol(
            INamedTypeSymbol classSymbol)
        {
            return classSymbol.GetMembers()
                .OfType<IFieldSymbol>()
                .First();
        }

        public static AttributeData GetAttributeData(
            IFieldSymbol field)
        {
            return field.GetAttributes().First();
        }

    }
}
