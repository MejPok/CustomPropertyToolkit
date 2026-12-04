using Attributes.Validation;
using Generator.ValidationRules;
using Generator.ValidationRules.Rules;
using Microsoft.CodeAnalysis;
using System.Text;

namespace Generator
{
    /// <summary>
    /// Validation generator class that processes fields with validation attributes and generates corresponding validation code based on defined rules. Includes helpful methods for determining validation behavior and generating unique property names.
    /// </summary>
    public class ValidationGenerator
    {
        private static readonly List<IValidationRule> _validationRules = new List<IValidationRule>()
        {
            new MaxLengthRule(),
            new NumbersOnlyRule(),
            new CompareToRule(),
            new EmailRule(),
            new PhoneNumberRule(),
            new ValueRangeRule()
        };

        public static bool ValidateAttribute(ref StringBuilder source, IFieldSymbol field, string propertyName)
        {

            foreach (var attribute in field.GetAttributes())
            {
                var attributeName =
                    attribute.AttributeClass?.ToDisplayString(); //get the name

                if (attributeName == null)
                {
                    continue;
                }


                var validationRule = _validationRules.FirstOrDefault(x => x.AttributeName == attributeName);
                if (validationRule != null)
                {
                    validationRule.Generate(source, field, propertyName, attribute);
                }

            }


            return true;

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
