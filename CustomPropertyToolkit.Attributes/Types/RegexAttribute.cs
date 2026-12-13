using Attributes.Validation;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using Validation.Core.Rules;

namespace Attributes.Types
{
    [DefaultValidationBehavior(ValidationBehavior.Strict)]
    [UseRule(typeof(RegexRule))]
    [AttributeUsage(AttributeTargets.Field)]
    public class RegexAttribute : ValidationAttribute
    {
        string regex;
        Regex regexCheck;
        public RegexAttribute(string regex)
        {
            this.regex = regex;
        }
        public RegexAttribute(Regex regex)
        {
            this.regexCheck = regex;
        }
    }
}
