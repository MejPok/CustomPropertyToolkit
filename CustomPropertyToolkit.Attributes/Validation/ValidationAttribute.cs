using System;
using System.Collections.Generic;
using System.Text;

namespace Attributes.Validation
{
    public abstract class ValidationAttribute : Attribute
    {
        public virtual ValidationBehavior Behavior
        { get; set; } =
            ValidationBehavior.AllowInvalid;
    }
}
