using Generator.ValidationRules;
using System.Text;

namespace Generator.ValidationRules.Rules
{
    /// <summary>
    /// Represents a validation rule for maximum length of a field.
    /// </summary>
    internal class MaxLengthRule : IValidationRule
    {
        public string AttributeName => "Attributes.Types.MaxLengthAttribute";
        public string RuleName { get; } = "Max Length Rule";

        public void Generate(
            StringBuilder source,
            Microsoft.CodeAnalysis.IFieldSymbol field,
            string propertyName,
            Microsoft.CodeAnalysis.AttributeData attribute)
        {
            source.AppendLine($"            //{RuleName}");

            source.AppendLine($"string maxLengthVal = string.Empty;");
            source.AppendLine($"maxLengthVal += value;");
            source.AppendLine($"if(maxLengthVal.Length > {attribute.ConstructorArguments[0].Value})");
            source.AppendLine("{");
            source.AppendLine($"{propertyName}ValidationResults.Add(global::Attributes.Validation.ValidationResult.Failure(\"Value is too long.\"));");
            source.AppendLine("     " + ValidationGenerator.GenerateInvalidAllowanceCheck(attribute));
            source.AppendLine("}");
        }

    }
}
