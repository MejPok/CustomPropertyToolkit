using System;
using System.Collections.Generic;
using System.Text;

namespace Attributes.Validation
{
    /// <summary>
    /// Represents an attribute that defines validation behavior for a field. Allowing for modifiable behavior of invalidated values, instead of default behavior.
    /// </summary>
    public abstract class ValidationAttribute : Attribute
    {
        public virtual ValidationBehavior Behavior
        { get; set; } =
            ValidationBehavior.AllowInvalid;
    }
}
