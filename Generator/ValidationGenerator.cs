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
            new NumbersOnlyRule()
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
            if (attribute.ConstructorArguments.Length < 2)
            {
                return $"allowSetting = false;";
            }
            else
            {
                string value = attribute.ConstructorArguments[1].Value?.ToString() ?? "false";
                value = value.ToLowerInvariant();
                return $"if(!{value}) allowSetting = false;";

            }

        }
    }
}
