using Microsoft.CodeAnalysis;
using System;
using System.Text;

namespace Generator.ValidationRules.Rules
{
    public class ValueRangeRule : IValidationRule
    {
        public string AttributeName => "Attributes.Types.ValueRangeAttribute";

        public string RuleName => "Value Range Rule";

        public void Generate(
            StringBuilder source,
            IFieldSymbol field,
            string propertyName,
            AttributeData attribute)
        {
            source.AppendLine($"// {RuleName}");

            var min = attribute.ConstructorArguments[0].Value;
            var max = attribute.ConstructorArguments[1].Value;

            source.AppendLine($"var stringVal = value + \"\";");
            source.AppendLine($"if(double.TryParse(stringVal, out var parsedValue)){{");
            source.AppendLine($"    if(parsedValue < (double){min} || parsedValue > (double){max})");
            source.AppendLine("     {");
            source.AppendLine($"        if(int.TryParse({min} + \"\", out var minVal) && int.TryParse({max} + \"\", out var maxVal)) {{");
            source.AppendLine($"            {propertyName}ValidationResults.Add(global::Attributes.Validation.ValidationResult.Failure($\"Value must be between {{minVal}} and {{maxVal}}.\"));");

            source.AppendLine("         } else {");
            source.AppendLine($"            {propertyName}ValidationResults.Add(global::Attributes.Validation.ValidationResult.Failure(\"Value must be between {min} and {max}.\"));");
            source.AppendLine("         }");
            source.AppendLine("     }");
            source.AppendLine("}");

        }
    }
}