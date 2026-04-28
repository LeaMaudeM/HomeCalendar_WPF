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
    public partial class MainWindow : Window, HomeViewInterface
    {
        private string? _folderPath;
        private string _filePath = "";
        private bool newDB = false;
        private Presenter _presenter;

        public MainWindow()
        {
            InitializeComponent();
            string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string calendarsPath = Path.Combine(documentsPath, "Calendar");

            if (!Directory.Exists(calendarsPath))
            {
                Directory.CreateDirectory(calendarsPath);
                newDB = true;
            }

            OpenFolderDialog dialog = new OpenFolderDialog();
            dialog.Multiselect = false;
            dialog.Title = "Select a folder";
            dialog.InitialDirectory = calendarsPath;
            _folderPath = calendarsPath;

            if (dialog.ShowDialog() == true)
            {
                _folderPath = dialog.FolderName;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.OverwritePrompt = false;
            saveFileDialog.Filter = "Database Files (*.db)|*.db";
            saveFileDialog.DefaultExt = ".db";
            saveFileDialog.InitialDirectory = _folderPath;

            if (saveFileDialog.ShowDialog() == true)
            {
                _filePath = saveFileDialog.FileName;
                _folderPath = Path.GetDirectoryName(_filePath);
                if (!File.Exists(_filePath))
                {
                    File.Create(_filePath).Close();
                    newDB = true;
                }
            }
            else
            {
                Application.Current.Shutdown();
            }

            filenameTextBlock.Text = _filePath.Split('\\').Last();
            _folderPath ??= calendarsPath;

            _presenter = new Presenter(this, _filePath, newDB);
        }

        public void loadNewFileButton_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.OverwritePrompt = true;
            saveFileDialog.Filter = "Database Files (*.db)|*.db";
            saveFileDialog.DefaultExt = ".db";
            saveFileDialog.OverwritePrompt = false;
            saveFileDialog.InitialDirectory = _folderPath;

            if (saveFileDialog.ShowDialog() == true)
            {
                _filePath = saveFileDialog.FileName;
                _folderPath = Path.GetDirectoryName(_filePath);
                if (!File.Exists(_filePath))
                {
                    File.Create(_filePath).Close();
                }
            }
            filenameTextBlock.Text = _filePath.Split('\\').Last(); 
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

        public void displayErrorMessage(string message)
        {
            messageTextBlock.Foreground = Brushes.Red;
            messageTextBlock.Text = message;
        }

        public void displaySuccessMessage(string message)
        {
            messageTextBlock.Foreground = Brushes.Green;
            messageTextBlock.Text = message;
        }

        public void loadNewFile()
        {
            // TODO.
        }

        public void loadLastFile()
        {
            // TODO.
        }

        public void updateCurrentFileName(string filename)
        {
            // TODO.
        }
    }
}