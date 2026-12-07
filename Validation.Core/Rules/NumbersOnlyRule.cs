using Generator.ValidationRules;
using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Text;

namespace Generator.ValidationRules.Rules
{
    /// <summary>
    /// Represents a validation rule for ensuring a field contains only numeric values.
    /// </summary>
    internal class NumbersOnlyRule : IValidationRule
    {
        public string AttributeName => "Attributes.Types.NumbersOnlyAttribute";
        public string RuleName { get; } = "Numbers Only Rule";
        public void Generate(StringBuilder source, IFieldSymbol field, string propertyName, AttributeData attribute)
        {
            source.AppendLine($"            //{RuleName}");
            source.AppendLine($"string isNumberVal = string.Empty;");
            source.AppendLine($"isNumberVal += value;");
            source.AppendLine($"if(!System.Text.RegularExpressions.Regex.IsMatch(isNumberVal, \"^[0-9]*$\"))");
            source.AppendLine("{");
            source.AppendLine($"    {propertyName}ValidationResults.Add(global::Attributes.Validation.ValidationResult.Failure(\"Value is not numeric.\"));");
            source.AppendLine("     " + ValidationGenerator.GenerateInvalidAllowanceCheck(attribute));
            source.AppendLine("} else {");

            source.AppendLine("     if(!(int.TryParse(isNumberVal, out int result))){");
            source.AppendLine($"        {propertyName}ValidationResults.Add(global::Attributes.Validation.ValidationResult.Failure(\"Value cannot be parsed as an integer.\"));");
            source.AppendLine("         " + ValidationGenerator.GenerateInvalidAllowanceCheck(attribute));

            source.AppendLine("     }");


            source.AppendLine("}");




        }
    }
}
