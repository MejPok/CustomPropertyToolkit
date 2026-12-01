using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Text;

namespace Generator.ValidationRules.Rules
{
    internal class NumbersOnlyRule : IValidationRule
    {
        public string AttributeName => "Attributes.NumbersOnlyAttribute";

        public void Generate(StringBuilder source, IFieldSymbol field, AttributeData attribute)
        {

            source.AppendLine($"if(!System.Text.RegularExpressions.Regex.IsMatch(value, \"^[0-9]*$\")) return;");
        }
    }
}
