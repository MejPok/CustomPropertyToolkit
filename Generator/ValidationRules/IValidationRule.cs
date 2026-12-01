using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Text;

namespace Generator.ValidationRules
{
    public interface IValidationRule
    {
        string AttributeName { get; }
        
        void Generate(
            StringBuilder source,
            IFieldSymbol field,
            string propertyName,
            AttributeData attribute);
    }
}
