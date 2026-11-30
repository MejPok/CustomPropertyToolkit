using CustomPropertyToolkit.Attributes;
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
        [MaxLength(4)]
        public string _message = "meow";
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }
    }
}