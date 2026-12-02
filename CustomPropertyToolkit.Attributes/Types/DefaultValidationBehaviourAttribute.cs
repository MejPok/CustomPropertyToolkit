using Attributes.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Attributes.Types
{
    [AttributeUsage(AttributeTargets.Class)]
    internal class DefaultValidationBehaviorAttribute : Attribute
    {
        public ValidationBehavior Behavior { get; }

        public DefaultValidationBehaviorAttribute(ValidationBehavior behavior)
        {
            Behavior = behavior;
        }
    }
}
