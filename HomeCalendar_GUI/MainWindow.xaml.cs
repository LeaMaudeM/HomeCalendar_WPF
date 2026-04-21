using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HomeCalendar_GUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public void loadNewFileButton_Click(object sender, RoutedEventArgs e)
        {

        }

        public void loadLastFileButton_Click(Object sender, RoutedEventArgs e)
        {

        }

        public void settingsButton_Click(Object sender, RoutedEventArgs e)
        {

        }

        private void addEventButton_Click(object sender, RoutedEventArgs e)
        {
            EventWindow window = new EventWindow();
            window.Owner = this;
            window.ShowDialog();
        }
    }
}