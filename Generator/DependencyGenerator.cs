using Generator;
using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Attributes
{
    public class DependencyGenerator
    {
        public void GenerateDictionaryIntoFile(ref StringBuilder source)
        {
            source.AppendLine($"// Dependency dictionary for properties");
            string dictionaryDefinition = "public Dictionary<string, List<string>> propertyDependencies = new Dictionary<string, List<string>>(){ ";
            source.AppendLine(dictionaryDefinition);

            for(int i = 0; i < propertyDependencies.Count; i++)
            {
                KeyValuePair<string, List<string>> pair = propertyDependencies.ElementAt(i);
                source.AppendLine($"{{ \"{pair.Key}\", new List<string> {{ {string.Join(", ", pair.Value.Select(value => $"\"{value}\""))} }} }},");
                if (propertyDependencies.Count > 1 && i != 0 && i != propertyDependencies.Count - 1)
                {
                    source.Append(",");
                }
            }
            source.AppendLine("};");
        }

        private Dictionary<string, List<string>> propertyDependencies = new();

        private void AddDependency(string dependency, string dependentProperty)
        {
            if (!propertyDependencies.ContainsKey(dependency))
            {
                propertyDependencies[dependency] = new List<string>();
            }

            if (!propertyDependencies[dependency].Contains(dependentProperty))
            {
                propertyDependencies[dependency].Add(dependentProperty);
            }
        }

        public void GenerateWholeDependencyDictionary(IEnumerable<IFieldSymbol> fields)
        {
            foreach (var field in fields)
            {
                foreach (var attribute in field.GetAttributes())
                {
                    var ruleAttribute = attribute.AttributeClass?
                        .GetAttributes()
                        .FirstOrDefault(x =>
                            x.AttributeClass?.Name == "CreateDependenciesAttribute");

                    if (ruleAttribute == null)
                        continue;

                    // get the index of the dependency argument
                    var indexes = ruleAttribute.ConstructorArguments[0].Values;
                    if (indexes.Length == 0 || indexes[0].Value is not int constructorIndex)
                        continue;

                    // Check whether the index exists
                    if (constructorIndex >= attribute.ConstructorArguments.Length)
                        continue;

                    // Get the actual dependency name
                    var dependencyName = attribute.ConstructorArguments[constructorIndex]
                        .Value as string;

                    if (dependencyName == null)
                        continue;

                    // Get the name of the property generated from this field
                    var propertyName = ValidationGenerator.CreateUnusedValidPropertyName(
                        field.Name, field.ContainingType); 

                    //then create a dependency
                    AddDependency(dependencyName, propertyName);
                }
            }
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
                            
                        }

                    }
                }

            }
        }

        


    }
}
