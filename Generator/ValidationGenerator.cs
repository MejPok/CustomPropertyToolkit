using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Text;

namespace Generator
{
    public class ValidationGenerator
    {
        public static bool ValidateAttribute(ref StringBuilder source, IFieldSymbol field)
        {
            foreach(var attribute in field.GetAttributes())
            {
                var attributeName =
                    attribute.AttributeClass?.ToDisplayString(); //get the name
                switch (attributeName) 
                {
                    case "CustomPropertyToolkit.Attributes.MaxLengthAttribute":
                        source.AppendLine($"if(value.Length > {attribute.ConstructorArguments[0].Value}) return;");

                        break;
                    default:
                        source.AppendLine($"//no validation found;");
                        break;
                }
                
            }


            return true;

        }

    }
}
