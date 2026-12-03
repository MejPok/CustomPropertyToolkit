using Attributes.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Attributes.Types
{
    [AttributeUsage(AttributeTargets.Class)]
    public class DefaultValidationBehaviorAttribute : Attribute
    {
        public ValidationBehavior Behavior { get; }

        public DefaultValidationBehaviorAttribute(ValidationBehavior behavior)
        {
            Behavior = behavior;
        }
    }
}
