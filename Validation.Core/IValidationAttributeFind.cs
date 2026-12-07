using System;
using System.Collections.Generic;
using System.Text;

namespace Validation.Core.Rules
{
    public interface IValidationAttributeFind
    {
        public string RuleName { get; }
        public string AttributeName { get; }
    }
}
