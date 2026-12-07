using Attributes;
using Attributes.Types;
using Attributes.Validation;
using Generator.ValidationRules.Rules;
using System.ComponentModel;
using System.Numerics;
using System.Windows;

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
        [MaxLength(20, Behavior = ValidationBehavior.AllowInvalid)] // sets the maximum length of the property to 20 characters,
        // and allows the user to enter more than 20 characters, but will show a validation error(Behavior = ValidationBehavior.AllowInvalid or ValidationBehavior.Strict)
        [Email] //automatically checks for email regex pattern
        public string _message = "email@example";

        [AutoProperty]
        [NumbersOnly] //only allows numbers to be entered into the property
        [CompareTo(nameof(MaxValue), ComparatorEnum.LessThan)] //compares the value of the property to the value of MaxValue

        public string intMessage = "0";
        public int MaxValue = 123;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            _message = "email@example.com";
            intMessage = "150";

            var rule = new MaxLengthRule<string>(20).Validate(_message);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            foreach(var error in MessageValidationResults)
            {
                MessageBox.Show(error.ErrorMessage);
            }
        }
    }
}