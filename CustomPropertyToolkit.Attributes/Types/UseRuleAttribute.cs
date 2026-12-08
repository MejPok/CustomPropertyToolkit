using System;
using System.Collections.Generic;
using System.Text;

namespace Attributes.Types
{
    [AttributeUsage(AttributeTargets.Class)]
    public class UseRuleAttribute : Attribute
    {
        public Type RuleType { get; }

        public UseRuleAttribute(Type ruleType)
        {
            RuleType = ruleType;
        }
    }
}
