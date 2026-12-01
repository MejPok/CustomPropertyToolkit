using System;
using System.Collections.Generic;
using System.Text;

namespace Attributes
{
    public sealed class NotifyPropertyChangedForAttribute : Attribute
    {
        public string[] PropertyNames { get; }

        public NotifyPropertyChangedForAttribute(params string[] propertyNames)
        {
            PropertyNames = propertyNames;
        }
    }
}
