using System;
using System.Collections.Generic;
using System.Text;

namespace Attributes.Validation
{
    [AttributeUsage(AttributeTargets.Class)]
    public class CreatesDependenciesAttribute : Attribute
    {
        public int[] ArgumentIndexes { get; }

        public CreatesDependenciesAttribute(params int[] argumentIndexes)
        {
            ArgumentIndexes = argumentIndexes;
        }
    }
}
