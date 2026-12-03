using Attributes;
using Attributes.Types;
using Attributes.Validation;
using System.ComponentModel;
using System.Numerics;
using System.Windows;

namespace Sample
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 
    public partial class MainWindow : Window
    {
    

        [AutoProperty]
        [MaxLength(7)]
        public string _message = "ass";

        [AutoProperty]
        [NumbersOnly]
        [CompareTo(nameof(MinValue), ComparatorEnum.LessThan)]
        public string intMessage = "0";
        public int MinValue = 123;
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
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