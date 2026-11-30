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
        public string textInput = "";
        public MainWindow()
        {
            InitializeComponent();
        }
    }
}