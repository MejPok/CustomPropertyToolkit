using System;
using System.Collections.Generic;
using System.Text;

namespace Attributes
{
    internal interface IAttributeInvalidation
    {
        public bool AllowInvalid { get; }
    }
}
