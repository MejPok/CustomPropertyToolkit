using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Attributes
{
    public class DependencyGenerator
    {
        public static string GenerateDependencyDictionary()
        {
            string dictionaryDefinition = "public Dictionary<string, List<string>> propertyDependencies = new Dictionary<string, List<string>>(); ";
            return dictionaryDefinition;
        }


    }
}
