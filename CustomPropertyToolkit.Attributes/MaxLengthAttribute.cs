using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class MaxLengthAttribute : Attribute, IAttributeInvalidation
    {
        public double Length { get; }

        public bool AllowInvalid { get; }

        public MaxLengthAttribute(double Length, bool allowInvalid = false)
        {
            this.Length = Length;
            this.AllowInvalid = allowInvalid;
        }

    }

    
}
