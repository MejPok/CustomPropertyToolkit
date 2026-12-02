using System;
using System.Collections.Generic;
using System.Text;

namespace Generator.ValidationRules.Rules
{
    internal class GreaterThanRule : IValidationRule
    {
        public string AttributeName => "Attributes.Types.GreaterThanAttribute";
        public string RuleName { get; } = "Greater than Rule";

        public void Generate(StringBuilder source, Microsoft.CodeAnalysis.IFieldSymbol field, string propertyName, Microsoft.CodeAnalysis.AttributeData attribute)
        {
            source.AppendLine($"            //{RuleName}");

            var otherProperty = attribute.ConstructorArguments[0].Value.ToString();
            source.AppendLine("if(int.TryParse(value, out int parsedValue)) {");
            source.AppendLine($"    if(parsedValue <= {otherProperty})");
            source.AppendLine("     {");
            source.AppendLine($"        {propertyName}ValidationResults.Add(global::Attributes.Validation.ValidationResult.Failure(\"Value must be greater than {otherProperty}.\"));");
            source.AppendLine("         " +ValidationGenerator.GenerateInvalidAllowanceCheck(attribute));
            source.AppendLine("     }");
            source.AppendLine("} else {");
            source.AppendLine($"    {propertyName}ValidationResults.Add(global::Attributes.Validation.ValidationResult.Failure(\"Value is not a number\"));");
            source.AppendLine("     " + ValidationGenerator.GenerateInvalidAllowanceCheck(attribute));
            source.AppendLine("}");


        }

    }
}
