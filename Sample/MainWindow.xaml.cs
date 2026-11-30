using CustomPropertyToolkit.Attributes;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using System.ComponentModel;
using System.Windows;

namespace Sample
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        [AutoProperty]
        public string message = "meow";

        public event PropertyChangedEventHandler? PropertyChanged;
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            textOutput.Text = Message;
        }
    }
}