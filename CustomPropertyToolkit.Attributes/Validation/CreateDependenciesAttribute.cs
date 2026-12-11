using System;
using System.Collections.Generic;
using System.Text;

namespace Attributes.Validation
{
    [AttributeUsage(AttributeTargets.Class)]
    public class CreateDependenciesAttribute : Attribute
    {
        public int[] ArgumentIndexes { get; }

        public CreateDependenciesAttribute(params int[] argumentIndexes)
        {
            ArgumentIndexes = argumentIndexes;
        }
    }
}
