
using Validation.Core.Rules;
using System.ComponentModel;
using System.Numerics;
using System.Windows;
using Validation.Core;
using Attributes.Types;
using Attributes.Validation;

namespace Sample
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 
    public partial class MainWindow : Window //class must be partial for the source generator to work
    {
        //Implementing INotifyPropertyChanged is not necessary, the source generator will automatically implement it for you, if u do, then it isnt a problem aswell.

        [AutoProperty]
        [MaxLength(14, Behavior = ValidationBehavior.Strict)]
        [MinLength(2, Behavior = ValidationBehavior.AllowInvalid)]
        [NumbersOnly(Behavior = ValidationBehavior.AllowInvalid)]
        [ValueRangeProperties(nameof(IntMessage), nameof(MaxValue))]
        public string message = "hey";

        [AutoProperty]
        [NumbersOnly]
        [MaxLength(5)]
        public string intMessage = "0";
        public int MaxValue = 123;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            /*
            var rule = new MaxLengthRule(20).Validate("hehe");
            var ruleset = new ValidationRuleSet<string>();

            ruleset.AddValidationRule(new MaxLengthRule(5));
            ruleset.AddValidationRule(new NumbersOnlyRule());


            var result = ruleset.Validate("123"); 

            MessageBox.Show($"IsValid: {result}, ErrorCount: {ruleset.ErrorMessages.Count}"); */
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            /*
            foreach(var error in MessageValidationResults)
            {
                MessageBox.Show(error.ErrorMessage);
            }
            */
        }
    }
}