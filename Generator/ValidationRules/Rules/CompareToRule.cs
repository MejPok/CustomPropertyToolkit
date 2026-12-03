using Attributes.Types;
using Attributes.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Generator.ValidationRules.Rules
{
    /// <summary>
    /// Represents a validation rule for comparing field values.
    /// </summary>
    internal class CompareToRule : IValidationRule
    {
        public string AttributeName => "Attributes.Types.CompareToAttribute";
        public string RuleName { get; } = "Compare To Rule";

        public void Generate(StringBuilder source, Microsoft.CodeAnalysis.IFieldSymbol field, string propertyName, Microsoft.CodeAnalysis.AttributeData attribute)
        {
            source.AppendLine($"                  //{RuleName}");

            var otherProperty = attribute.ConstructorArguments[0].Value.ToString();
            var comparator = attribute.ConstructorArguments[1].Value;
            
            string comparisonOperator = Convert.ToInt32(comparator) switch
            {
                (int)ComparatorEnum.GreaterThan => ">",
                (int)ComparatorEnum.GreaterThanOrEqualTo => ">=",
                (int)ComparatorEnum.LessThan => "<",
                (int)ComparatorEnum.LessThanOrEqualTo => "<=",
                (int)ComparatorEnum.EqualTo => "==",
                _ => throw new NotImplementedException($"Comparator '{comparator}' is not implemented.")
            };

            source.AppendLine("if(int.TryParse(value, out int parsedValue)) {");
            source.AppendLine($"    if(!(parsedValue {comparisonOperator} {otherProperty}))");
            source.AppendLine("     {");
            source.AppendLine($"        {propertyName}ValidationResults.Add(global::Attributes.Validation.ValidationResult.Failure(\"Value must be {comparisonOperator} than {otherProperty}.\"));");
            source.AppendLine("         " +ValidationGenerator.GenerateInvalidAllowanceCheck(attribute));
            source.AppendLine("     }");
            source.AppendLine("} else {");
            source.AppendLine($"    {propertyName}ValidationResults.Add(global::Attributes.Validation.ValidationResult.Failure(\"Value is not a number\"));");
            source.AppendLine("     " + ValidationGenerator.GenerateInvalidAllowanceCheck(attribute));
            source.AppendLine("}");


        }

    }
}
