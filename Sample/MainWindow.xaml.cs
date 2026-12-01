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
        [MaxLength(7)]
        [NumbersOnly]
        public string _message = "meow";

        [AutoProperty]
        [MaxLength(7)]
        public int intMessage = 5;
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }
    }
}