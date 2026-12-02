using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class NumbersOnlyAttribute : Attribute, IAttributeInvalidation
    {
        NumbersOnlyAttribute(bool allowInvalid)
        {
            AllowInvalid = allowInvalid;
        }

        public bool AllowInvalid { get; }
    }

    
}
