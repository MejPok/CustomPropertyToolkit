using System.Text;

namespace Generator.ValidationRules.Rules
{
    internal class MaxLengthRule : IValidationRule
    {
        public string AttributeName => "Attributes.MaxLengthAttribute";
        public void Generate(
            StringBuilder source,
            Microsoft.CodeAnalysis.IFieldSymbol field,
            Microsoft.CodeAnalysis.AttributeData attribute)
        {
            
            source.AppendLine($"string stringVal = string.Empty;");
            source.AppendLine($"stringVal += value;");
            source.AppendLine($"if(stringVal.Length > {attribute.ConstructorArguments[0].Value}) return;");
        }

    }
}
