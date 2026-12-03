using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Text;

namespace Generator.ValidationRules
{
    /// <summary>
    /// Interface for defining validation rules. Each rule must specify the attribute it applies to and implement the Generate method to produce the necessary validation code.
    /// </summary>
    public interface IValidationRule
    {
        string AttributeName { get; }
        public string RuleName { get; }


        void Generate(
            StringBuilder source,
            IFieldSymbol field,
            string propertyName,
            AttributeData attribute);
    }
}
