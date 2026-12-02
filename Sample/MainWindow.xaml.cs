using Attributes;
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
        [MaxLength(7, false)]
        public string _message = "meow";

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