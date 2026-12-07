using System;
using System.Collections.Generic;
using System.Text;

namespace Validation.Core.Rules
{
    /// <summary>
    /// Defines the comparison operators for validation. Used with CompareToAttribute to specify the type of comparison to perform between two properties.
    /// </summary>
    public enum ComparatorEnum
    {
        GreaterThan,
        GreaterThanOrEqualTo,
        LessThan,
        LessThanOrEqualTo,
        EqualTo
    }
}
