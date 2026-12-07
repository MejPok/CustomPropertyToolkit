using Attributes.Validation;
using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Text;
namespace Generator.ValidationRules.Rules
{
    public class EmailRule : IValidationRule<string>
    {
        public string AttributeName => "Attributes.Types.EmailAttribute";

        public string RuleName => "Email Rule";

        public void Generate(StringBuilder source, IFieldSymbol field, string propertyName, AttributeData attribute)
        {
            source.AppendLine($"            //{RuleName}");

            source.AppendLine("if(string.IsNullOrWhiteSpace(value)) {");

            source.AppendLine($"    {propertyName}ValidationResults.Add(global::Attributes.Validation.ValidationResult.Failure(\"Empty email value.\"));");
            source.AppendLine("     " + ValidationGenerator.GenerateInvalidAllowanceCheck(attribute));

            source.AppendLine("}");

            source.AppendLine("const string pattern = @\"^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$\";");
            source.AppendLine("if(!global::System.Text.RegularExpressions.Regex.IsMatch(value.Trim(), pattern, global::System.Text.RegularExpressions.RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(100))){");

            source.AppendLine($"    {propertyName}ValidationResults.Add(global::Attributes.Validation.ValidationResult.Failure(\"Not valid email format.\"));");
            source.AppendLine("     " + ValidationGenerator.GenerateInvalidAllowanceCheck(attribute));

            source.AppendLine("}");
        }

        public ValidationResult Validate(string value)
        {
            throw new NotImplementedException();
        }
    }
}
