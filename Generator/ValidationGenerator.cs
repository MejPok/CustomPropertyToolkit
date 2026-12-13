using Attributes.Validation;
using Microsoft.CodeAnalysis;
using System.Text;

namespace Generator
{
    /// <summary>
    /// Validation generator class that processes fields with validation attributes and generates corresponding validation code based on defined rules. Includes helpful methods for determining validation behavior and generating unique property names.
    /// </summary>
    public class ValidationGenerator
    {
        public static bool ValidateAttribute(ref StringBuilder source, IFieldSymbol field, string propertyName)
        {

            var propertyType = field.Type.ToDisplayString(
                SymbolDisplayFormat.FullyQualifiedFormat
            );

            source.AppendLine("// revalidation function");
            source.AppendLine($"    public bool Validate{propertyName}({propertyType} value)");
            source.AppendLine("     {");
            source.AppendLine("     bool allowSetting = true;");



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
                    x.AttributeClass?.Name == "UseRuleAttribute");

                if (ruleAttribute != null)
                {
                    var ruleType = ruleAttribute.ConstructorArguments[0].Value
                        as INamedTypeSymbol;

                    if (ruleType != null)
                    {

                        if (ruleType.IsGenericType)
                        {
                            var definition = ruleType.OriginalDefinition;
                            if (definition.Arity != 1)
                                continue;

                            ruleType = definition.Construct(field.Type);
                        }

                        var dependencyIndexes = GetDependencyArgumentIndexes(attribute);

                        var constructorArgs = new List<string>();

                        for (int i = 0; i < attribute.ConstructorArguments.Length; i++)
                        {
                            var argument = attribute.ConstructorArguments[i];

                            if (dependencyIndexes.Contains(i))
                            {
                                // This argument represents another property.
                                var dependencyName = argument.Value?.ToString();

                                constructorArgs.Add($"() => {dependencyName}");
                            }
                            else
                            {
                                // Normal constructor argument.
                                constructorArgs.Add(GetConstructorArgument(argument));
                            }
                        }

                        string arguments = string.Join(", ", constructorArgs);

                        var ruleName = propertyName + ruleType.Name.Replace(" ", "");
                        source.AppendLine($"    // {ruleType.Name}");

                        source.AppendLine($"    var {ruleName} = new {ruleType.ToDisplayString()}({arguments}).Validate(value);");
                        source.AppendLine("     if(!" + $"{ruleName}.IsValid){{");
                        source.AppendLine($"        {propertyName}ValidationResults.Add({ruleName});");
                        source.AppendLine("         " + GenerateInvalidAllowanceCheck(attribute));
                        source.AppendLine("     }");

                    }
                }

            }
            source.AppendLine($"                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof({propertyName}HasErrors)));");
            source.AppendLine($"                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasErrors)));");
            source.AppendLine($"                ErrorsChanged?.Invoke(\r\n    this,\r\n    new DataErrorsChangedEventArgs(nameof({propertyName}))\r\n);");

            source.AppendLine("return allowSetting;");

            source.AppendLine("}");
            return true;

        }

        private static int[] GetDependencyArgumentIndexes(AttributeData attribute)
        {
            var metadata = attribute.AttributeClass?
                .GetAttributes()
                .FirstOrDefault(x =>
                    x.AttributeClass?.ToDisplayString() ==
                    "Attributes.Validation.CreateDependenciesAttribute");

            if (metadata == null || metadata.ConstructorArguments.Length == 0)
                return Array.Empty<int>();

            return metadata.ConstructorArguments[0].Values
                .Select(x => Convert.ToInt32(x.Value))
                .ToArray();
        }

        private static string GetConstructorArgument(TypedConstant argument)
        {
            if (argument.Type?.TypeKind == TypeKind.Enum)
            {
                var enumType = argument.Type.ToDisplayString();

                var enumValue = Convert.ToInt32(argument.Value);

                var enumMember = argument.Type
                    .GetMembers()
                    .OfType<IFieldSymbol>()
                    .FirstOrDefault(x =>
                        Convert.ToInt32(x.ConstantValue) == enumValue);

                if (enumMember != null)
                {
                    return $"{enumType}.{enumMember.Name}";
                }
            }

            return argument.Value?.ToString() ?? string.Empty;
        }

        public static string GenerateInvalidAllowanceCheck(Microsoft.CodeAnalysis.AttributeData attribute)
        {
            if (!allowsInvalid(attribute))
            {
                return "allowSetting = false;";
            }
            else
            {
                return "//allows invalid values";
            }


        }

        static bool allowsInvalid(AttributeData attribute)
        {
            // whether developer explicitly overrode the behvaiour of attribute
            var explicitBehavior = attribute.NamedArguments.FirstOrDefault(x => x.Key == "Behavior");

            if (explicitBehavior.Value.Value is not null)
            {
                return Convert.ToInt32(explicitBehavior.Value.Value)
    == (int)ValidationBehavior.AllowInvalid;
                //compares the values of the enums, if its invalid retyped then send true
            }

            //check the default values

            var metadata = attribute.AttributeClass?
        .GetAttributes()
        .FirstOrDefault(x =>
            x.AttributeClass?.Name == "DefaultValidationBehaviorAttribute");


            if (metadata is null)
                return true; // if nothing found then allow invalids

            var defaultBehavior = metadata.ConstructorArguments[0].Value;

            return Convert.ToInt32(defaultBehavior)
                == (int)ValidationBehavior.AllowInvalid; //if its invalid send true

        }

        public static string CreateUnusedValidPropertyName(string fieldName, INamedTypeSymbol type)
        {


            if (fieldName.StartsWith("_", StringComparison.Ordinal))
                fieldName = fieldName.Substring(1); //odmazu _



            var propertyName =
                char.ToUpperInvariant(fieldName[0]) + fieldName.Substring(1);

            bool invalidPropName = false;

            if (type.GetMembers($"{propertyName}").Any() || type.GetMembers($"{propertyName}IsValid").Any() || type.GetMembers($"{propertyName}ValidationResults").Any())
            {
                invalidPropName = true;
            }

            if (invalidPropName)
            {
                throw new Exception($"Property name '{propertyName}' is already in use by the class '{type.Name}'. Please choose a different field name in '{type.Name}'.");
            }
            else
            {
                return propertyName;
            }
        }


    }
}
