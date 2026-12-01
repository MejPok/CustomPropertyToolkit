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

        public static bool ValidateAttribute(ref StringBuilder source, IFieldSymbol field)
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
                    validationRule.Generate(source, field, attribute);
                }

            }


            return true;

        }

    }
}
