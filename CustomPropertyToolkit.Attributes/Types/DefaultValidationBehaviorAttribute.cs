using Attributes.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Attributes.Types
{
    /// <summary>
    /// Specifies the default on invalid, validation behavior for an attribute when no specific behavior is defined.
    /// </summary>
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
