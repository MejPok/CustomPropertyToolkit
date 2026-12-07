using System;
using System.Collections.Generic;
using System.Text;

namespace Generator.ValidationRules
{
    public interface IValidationAttributeFind
    {
        public string RuleName { get; }
        public string AttributeName { get; }
    }
}
