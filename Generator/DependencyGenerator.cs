using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Attributes
{
    public class DependencyGenerator
    {
        public static void GenerateWholeDependencyDictionary(ref StringBuilder source, IEnumerable<IFieldSymbol> fields)
        {   
            //the diea is to create the dictionary first and then create in in the generator.
        }
        public static void GenerateDependencyDictionary(ref StringBuilder source, IFieldSymbol field, string propertyName)
        {

            foreach (var attribute in field.GetAttributes())
            {
                var attributeName =
                    attribute.AttributeClass?.ToDisplayString(); //get the name

                if (attributeName == null)
                {
                    continue;
                }

                var ruleAttribute = attribute.AttributeClass?
                .GetAttributes()
                .FirstOrDefault(x =>
                    x.AttributeClass?.Name == "CreatePropertyDependenciesAttribute");

                if (ruleAttribute != null)
                {
                    var ruleType = ruleAttribute.ConstructorArguments[0].Value
                        as INamedTypeSymbol;

                    if (ruleType != null)
                    {
                        string constructorArgs = string.Empty;
                        for (int i = 0; i < attribute.ConstructorArguments.Length; i++)
                        {
                            if (i > 0)
                            {
                                constructorArgs += ", ";
                            }
                            constructorArgs += attribute.ConstructorArguments[i].Value?.ToString() ?? string.Empty;
                            source.AppendLine("{"MinValue", new List<string> { $"" }");
                        }

                    }
                }

            }
        }

        


    }
}
