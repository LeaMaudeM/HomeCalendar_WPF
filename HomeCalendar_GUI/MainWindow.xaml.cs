using Calendar;
using Microsoft.Win32;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace HomeCalendar_GUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private HomeCalendar _model;

        public MainWindow()
        {
            InitializeComponent();
            string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string calendarsPath = Path.Combine(documentsPath, "Calendar");
            if (!Directory.Exists(calendarsPath))
            {
                Directory.CreateDirectory(calendarsPath);
            }
            OpenFolderDialog dialog = new OpenFolderDialog();
            dialog.Multiselect = false;
            dialog.Title = "Select a folder";
            dialog.InitialDirectory = calendarsPath;

            if (dialog.ShowDialog() == true)
            {
                string folderPath = dialog.FolderName;

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.OverwritePrompt = false;
                saveFileDialog.Filter = "Database Files (*.db)|*.db";
                saveFileDialog.DefaultExt = ".db";
                saveFileDialog.InitialDirectory = folderPath;

                if (saveFileDialog.ShowDialog() == true)
                {
                    string filePath = saveFileDialog.FileName;
                    if (!File.Exists(filePath))
                    {
                        File.Create(filePath).Close();
                    }
                }
            }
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