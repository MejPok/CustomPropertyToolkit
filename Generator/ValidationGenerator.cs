using Attributes.Validation;
using Generator.ValidationRules;
using Generator.ValidationRules.Rules;
using Microsoft.CodeAnalysis;
using System.Text;

namespace Generator
{
    public class ValidationGenerator
    {
        private static readonly List<IValidationRule> _validationRules = new List<IValidationRule>()
        {
            new MaxLengthRule(),
            new NumbersOnlyRule(),
            new GreaterThanRule()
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

                source.AppendLine($"            {propertyName}ValidationResults.Clear();");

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
            var explicitBehavior = attribute.NamedArguments.FirstOrDefault(x => x.Key == "Behaviour");

            if (explicitBehavior.Value.Value is not null)
            {
                return Convert.ToInt32((string)explicitBehavior.Value.Value)
                    == (int)(Attributes.Validation.ValidationBehavior.AllowInvalid);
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


    }
}
