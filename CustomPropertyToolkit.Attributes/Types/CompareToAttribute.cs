using Attributes.Validation;
using System;
using System.Collections.Generic;
using System.Text;
using Validation.Core;
using Validation.Core.Rules;

namespace Attributes.Types
{
    /// <summary>
    /// This attribute is used to mark a FIELD for comparison validation.
    /// </summary>
    [CreatesDependencies(0)]
    [DefaultValidationBehavior(ValidationBehavior.AllowInvalid)]
    [UseRule(typeof(CompareToRule<string>))]
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class CompareToAttribute : ValidationAttribute
    {
        public string OtherProperty { get; }
        public ComparatorEnum Comparator { get; }
        public CompareToAttribute(string otherProperty, ComparatorEnum comparator)
        {
            OtherProperty = otherProperty;
            Comparator = comparator;
        }

        /*public int cenatiskuzakladni(){ 
         * int cena = 0;
         * if(pocetStran <= 20){
         *  cena =  pocetstart * 20; 
         * }
         * if(pocetStran > 20){
         *  cena = (pocetstart * 5) + (pocetStran - 20) * 3;
         * }
         * return cena
         * }
         
         public int finalCena(){
            if(jeStundet){
               return (int)(cenatiskuzakladni() * 0.2);
            }
            else{
                if(pocetstran >= 50){
                    return cenatiskuzakladni() * 0.1;
                } else {
                    return cenatiskuzakladni();
                }
            }
        }
         */
    }
}
