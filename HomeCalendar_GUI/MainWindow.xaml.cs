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
    /// Main window for the HomeCalendar app.
    /// Controls choosing, loading, remembering and, showing the chosen database file.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Stores the selected folder path
        /// Used to store the starting location when choosing a database file
        /// Nullable to check if a value has been assigned to it
        /// </summary>
        private string? _folderPath;
        /// <summary>
        /// Stores the absolute path of the loaded database file
        /// </summary>
        private string _filePath = "";
        /// <summary>
        /// Stores the path to the settings file in the appdata roaming file
        /// This is used to remember the last database file used
        /// </summary>
        private readonly string _settingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Calendar",
            "settings.ini"
        );
        public MainWindow()
        {
            InitializeComponent();
            string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string calendarsPath = Path.Combine(documentsPath, "Calendar");
            if (!Directory.Exists(calendarsPath))
            {
                Directory.CreateDirectory(calendarsPath);
            }
            string? lastFilePath = LoadLastFilePath();

            if (lastFilePath == null)
            {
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
                    if (!File.Exists(saveFileDialog.FileName))
                    {
                        File.Create(saveFileDialog.FileName).Close();
                    }

                    SetCurrentFileHelper(saveFileDialog.FileName);
                }
                else
                {
                    Application.Current.Shutdown();
                }
            }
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
                if (!File.Exists(saveFileDialog.FileName))
                {
                    File.Create(saveFileDialog.FileName).Close();
                }

                SetCurrentFileHelper(saveFileDialog.FileName);
            }
        }

        public void loadLastFileButton_Click(Object sender, RoutedEventArgs e)
        {
            string? lastFilePath = LoadLastFilePath();

            if (lastFilePath == null)
            {
                MessageBox.Show("No database file found");
                return;
            }

            SetCurrentFileHelper(lastFilePath);
        }

        private string? LoadLastFilePath()
        {
            if (!File.Exists(_settingsPath))
            {
                return null;
            }
            else
            {
                string path = File.ReadAllText(_settingsPath);
                if (File.Exists(path))
                {
                    return path;
                }
                return null;
            }
        }

        private void SetCurrentFileHelper(string filePath)
        {
            _filePath = filePath;
            _folderPath = Path.GetDirectoryName(_filePath);

            filenameTextBlock.Text = Path.GetFileName(_filePath);

            Directory.CreateDirectory(Path.GetDirectoryName(_settingsPath)!);
            File.WriteAllText(_settingsPath, _filePath);
        }

        public void settingsButton_Click(Object sender, RoutedEventArgs e) { }

        private void addEventButton_Click(object sender, RoutedEventArgs e)
        {
            EventWindow window = new EventWindow();
            window.Owner = this;
            window.ShowDialog();
        }
    }
}