using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Text;

namespace Generator.ValidationRules.Rules
{
    internal class PhoneNumberRule : IValidationRule
    {
        public string AttributeName => "Attributes.Types.PhoneNumberAttribute";

        public string RuleName => "Phone Number Rule";

        public void Generate(StringBuilder source, IFieldSymbol field, string propertyName, AttributeData attribute)
        {
                
            source.AppendLine($"            //{RuleName}");
            source.AppendLine("global::System.Text.RegularExpressions.Regex validatePhoneNumberRegex = new global::System.Text.RegularExpressions.Regex(\"^\\\\+?\\\\d{1,4}?[-.\\\\s]?\\\\(?\\\\d{1,3}?\\\\)?[-.\\\\s]?\\\\d{1,4}[-.\\\\s]?\\\\d{1,4}[-.\\\\s]?\\\\d{1,9}$\");");
            source.AppendLine($"if(!validatePhoneNumberRegex.IsMatch(value)) {{");
            source.AppendLine($"    {propertyName}ValidationResults.Add(global::Attributes.Validation.ValidationResult.Failure(\"Not a valid phone number.\"));");
            source.AppendLine("     " + ValidationGenerator.GenerateInvalidAllowanceCheck(attribute));
            source.AppendLine("}");
        }
    }
}
