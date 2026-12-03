using Attributes;
using Attributes.Types;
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
        [NumbersOnly]
        [CompareTo(nameof(MinValue), ComparatorEnum.GreaterThanOrEqualTo)]
        public string _message = "3";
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