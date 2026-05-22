using Calendar;
using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Data;

namespace HomeCalendar_GUI
{
    public class EventDisplay
    {
        public int Id { get; set; }
        public DateTime StartDateTime { get; set; }
        public string CategoryName { get; set; }
        public string Details { get; set; }
        public double DurationInMinutes { get; set; }
        public double BusyTimeInMinutes { get; set; }
    }

    /// <summary>
    /// Main window for the HomeCalendar app.
    /// Controls choosing, loading, remembering and, showing the chosen database file.
    /// </summary>
    public partial class MainWindow : Window, HomeViewInterface
    {
        private List<Category> _categories = null;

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

        /// <summary>
        /// The presenter the mainwindow passes the filepath to
        /// </summary>
        private Presenter? _presenter;

        public List<Category> Categories
        {
            get
            {
                return _categories;
            }
            set
            {
                _categories = value;
            }
        }

        /// <summary>
        /// Initializes the main window and handles startup logic
        /// Makes sure a default Calendar folder exists in the users documents folder
        /// Loads the last used database file if it exists
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string calendarsPath = Path.Combine(documentsPath, "Calendar");

            if (!Directory.Exists(calendarsPath))
            {
                Directory.CreateDirectory(calendarsPath);
            }

            _folderPath = calendarsPath;

            string? lastFilePath = LoadLastFilePath();

            if (lastFilePath != null)
            {
                _folderPath = Path.GetDirectoryName(lastFilePath) ?? calendarsPath;
                filenameTextBlock.Text = "No file loaded";
                return;
            }

            OpenFolderDialog dialog = new OpenFolderDialog();
            dialog.Multiselect = false;
            dialog.Title = "Select a folder";
            dialog.InitialDirectory = calendarsPath;

            if (dialog.ShowDialog() == true)
            {
                _folderPath = dialog.FolderName;
            }
            else
            {
                Application.Current.Shutdown();
                return;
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
                    SetCurrentFileHelper(saveFileDialog.FileName, true);
                }
                else
                    SetCurrentFileHelper(saveFileDialog.FileName, false);


                filenameTextBlock.Text = Path.GetFileName(_filePath);
            }
            else
            {
                Application.Current.Shutdown();
            }
        }

        public void LoadCategories(List<Category> categories)
        {
            _categories = categories;

            comboBox_categories.Items.Clear();
            foreach (Category cat in _categories)
            {
                comboBox_categories.Items.Add(cat);
            }
        }

        /// <summary>
        /// Controls the load new file button click event
        /// Allows the user to create or select a new database file
        /// Opens a SaveFileDialog, creates the file if it does not exist, updates the file and saves it to settings
        /// </summary>
        /// <param name="sender">The source of the event, the button</param>
        /// <param name="e">data associated with the click</param>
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
                    SetCurrentFileHelper(saveFileDialog.FileName, true);
                }
                else
                    SetCurrentFileHelper(saveFileDialog.FileName, false);
            }
        }

        /// <summary>
        /// Handles the load last file button click event
        /// loads the previously used database file if it exists
        /// 
        /// Reads the file path from settings, if no file is found it displays an error message,
        /// otherwise it loads the file
        /// </summary>
        /// <param name="sender">The source of the event, the button</param>
        /// <param name="e">data associated with the click</param>
        public void loadLastFileButton_Click(object sender, RoutedEventArgs e)
        {
            string? lastFilePath = LoadLastFilePath();

            if (lastFilePath == null)
            {
                MessageBox.Show("No database file found");
                return;
            }

            SetCurrentFileHelper(lastFilePath, false);
        }

        /// <summary>
        /// Loads the last database file used from the settings file
        /// </summary>
        /// <returns>The file path if it exists and is valid,
        /// null if the settings file does not exists or the stored path isnt valid</returns>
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

        /// <summary>
        /// Sets the current database
        /// 
        /// Updates the file and folder path
        /// updates UI to show the selected file name
        /// makes sure the settings directory exists
        /// saves the file path to the settings file so it will be loaded on next open
        /// </summary>
        /// <param name="filePath">The absolute path of the database file</param>
        /// <param name="newFile">If true, wipes and creates basic tables within the file. If False, loads the data from the file instead</param>
        private void SetCurrentFileHelper(string filePath, bool newFile)
        {
            _filePath = filePath;
            _folderPath = Path.GetDirectoryName(_filePath);

            filenameTextBlock.Text = Path.GetFileName(_filePath);

            Directory.CreateDirectory(Path.GetDirectoryName(_settingsPath)!);
            File.WriteAllText(_settingsPath, _filePath);

            _presenter = new Presenter(this, _filePath, newFile);
        }

        /// <summary>
        /// Handles the add event button click
        /// 
        /// Makes sure the database file is loaded before allowing the user to add events
        /// If no presenter is initialized and error message is shown
        /// Otherwise it opens the event window
        /// </summary>
        /// <param name="sender">The source of the event, the button</param>
        /// <param name="e">Event data associated with the click</param>
        private void addEventButton_Click(object sender, RoutedEventArgs e)
        {
            if (_presenter == null)
            {
                DisplayErrorMessage("Please load a database file first.");
                return;
            }
            EventWindow window = new EventWindow(_presenter);
            window.eventMainGrid.Background = mainGrid.Background;
            window.Owner = this;
            window.ShowDialog();

            DateTime? startDate = datePicker_start.SelectedDate == null ? null : (DateTime)datePicker_start.SelectedDate.Value.Date + TimeSpan.Parse(textBox_startTime.Text);
            DateTime? endDate = datePicker_end.SelectedDate == null ? null : (DateTime)datePicker_end.SelectedDate.Value.Date + TimeSpan.Parse(textBox_endTime.Text);
            Category? selectedCat = comboBox_categories.SelectedItem == null ? null : comboBox_categories.SelectedItem as Category;

            _presenter.FilterAndSummarize(startDate, endDate, selectedCat, chkbox_Cat.IsChecked.Value, chkbox_Month.IsChecked.Value);
        }

        /// <summary>
        /// Displays an error message to the user
        /// </summary>
        /// <param name="message">The error message to display.</param>
        public void DisplayErrorMessage(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        /// <summary>
        /// Displays a success message to the user
        /// </summary>
        /// <param name="message">The success message to display.</param>
        public void DisplaySuccessMessage(string message)
        {
            MessageBox.Show(message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void changeTheme_Click(object sender, RoutedEventArgs e)
        {
            if (mainGrid.Background == Brushes.DarkOliveGreen)
            {
                mainGrid.Background = Brushes.Honeydew;
            }
            else
            {
                mainGrid.Background = Brushes.DarkOliveGreen;
            }
        }


        public void DisplayDataGrid(List<Event> events, List<Category> categories, List<CalendarItem> calendarItems)
        {
            ClearDataGrid();

            List<EventDisplay> display = new List<EventDisplay>();

            foreach (Event ev in events)
            {
                CalendarItem item = null;
                foreach (CalendarItem cItem in calendarItems)
                {
                    if (cItem.EventID == ev.Id)
                    {
                        item = cItem;
                        break;
                    }
                }

                display.Add(new EventDisplay
                {
                    Id = ev.Id,
                    StartDateTime = ev.StartDateTime,
                    CategoryName = categories.First(c => c.Id == ev.Category).Description,
                    Details = ev.Details,
                    DurationInMinutes = ev.DurationInMinutes,
                    BusyTimeInMinutes = item != null ? item.BusyTime : 0
                });
            }

            DataGridTextColumn columnStartDate = new DataGridTextColumn();
            columnStartDate.Header = "Start Date";
            columnStartDate.Binding = new Binding("StartDateTime") { StringFormat = "dd/MM/yyyy" };
            Style styleSDT = new Style();
            styleSDT.Setters.Add(new Setter(TextBlock.TextAlignmentProperty,
            TextAlignment.Right));
            columnStartDate.CellStyle = styleSDT;
            events_display_datagrid.Columns.Add(columnStartDate);

            DataGridTextColumn columnStartTime = new DataGridTextColumn();
            columnStartTime.Header = "Start Time";
            columnStartTime.Binding = new Binding("StartDateTime") { StringFormat = "HH:mm:ss" };
            events_display_datagrid.Columns.Add(columnStartTime);

            DataGridTextColumn columnCategory = new DataGridTextColumn();
            columnCategory.Header = "Category";
            columnCategory.Binding = new Binding("CategoryName");
            events_display_datagrid.Columns.Add(columnCategory);

            DataGridTextColumn columnDescription = new DataGridTextColumn();
            columnDescription.Header = "Description";
            columnDescription.Binding = new Binding("Details");
            events_display_datagrid.Columns.Add(columnDescription);

            DataGridTextColumn columnDuration = new DataGridTextColumn();
            columnDuration.Header = "Duration";
            columnDuration.Binding = new Binding("DurationInMinutes") { StringFormat = "0.00" };
            Style styleD = new Style();
            styleD.Setters.Add(new Setter(TextBlock.TextAlignmentProperty,
            TextAlignment.Right));
            columnDuration.CellStyle = styleD;
            events_display_datagrid.Columns.Add(columnDuration);

            DataGridTextColumn columnBusyTime = new DataGridTextColumn();
            columnBusyTime.Header = "Busy Time";
            columnBusyTime.Binding = new Binding("BusyTimeInMinutes") { StringFormat = "0.00" };
            Style styleB = new Style();
            styleB.Setters.Add(new Setter(TextBlock.TextAlignmentProperty,
            TextAlignment.Right));
            columnBusyTime.CellStyle = styleB;
            events_display_datagrid.Columns.Add(columnBusyTime);

            events_display_datagrid.ItemsSource = display;
        }

        public void ClearDataGrid()
        {
            events_display_datagrid.ItemsSource = null;
            events_display_datagrid.Columns.Clear();
        }

        private void filter_by_category_Unchecked(object sender, RoutedEventArgs e)
        {
            comboBox_categories.SelectedItem = null;

            FilterDataChanged(sender, e);
        }

        private void FilterDataChanged(object sender, RoutedEventArgs e)
        {
            DateTime? startDate = datePicker_start.SelectedDate == null ? null : (DateTime)datePicker_start.SelectedDate.Value.Date + TimeSpan.Parse(textBox_startTime.Text);
            DateTime? endDate = datePicker_end.SelectedDate == null ? null : (DateTime)datePicker_end.SelectedDate.Value.Date + TimeSpan.Parse(textBox_endTime.Text);
            Category? selectedCat = comboBox_categories.SelectedItem == null ? null : comboBox_categories.SelectedItem as Category;

            try
            {
                _presenter.FilterAndSummarize(startDate, endDate, selectedCat, chkbox_Cat.IsChecked.Value, chkbox_Month.IsChecked.Value);
            }
            catch (NullReferenceException ex)
            {
                DisplayErrorMessage("Please load a calendar before filtering or summarizing!");
            }
        }

        public void DisplayMonthSummary(List<CalendarItemsByMonth> monthSummary)
        {
            ClearDataGrid();

            DataGridTextColumn columnDates = new DataGridTextColumn();
            columnDates.Header = "Month";
            columnDates.Binding = new Binding("Month") { StringFormat = "dd/MM/yyyy" };
            Style styleSDT = new Style();
            styleSDT.Setters.Add(new Setter(TextBlock.TextAlignmentProperty,
            TextAlignment.Right));
            columnDates.CellStyle = styleSDT;
            events_display_datagrid.Columns.Add(columnDates);

            DataGridTextColumn columnBusyTime = new DataGridTextColumn();
            columnBusyTime.Header = "Busy Time";
            columnBusyTime.Binding = new Binding("TotalBusyTime") { StringFormat = "0.00" };
            events_display_datagrid.Columns.Add(columnBusyTime);

            events_display_datagrid.ItemsSource = monthSummary;
        }

        public void DisplayCategorySummary(List<CalendarItemsByCategory> categorySummary)
        {
            ClearDataGrid();

            DataGridTextColumn columnCategories = new DataGridTextColumn();
            columnCategories.Header = "Category";
            columnCategories.Binding = new Binding("Category");
            Style styleSDT = new Style();
            columnCategories.CellStyle = styleSDT;
            events_display_datagrid.Columns.Add(columnCategories);

            DataGridTextColumn columnBusyTime = new DataGridTextColumn();
            columnBusyTime.Header = "Busy Time";
            columnBusyTime.Binding = new Binding("TotalBusyTime") { StringFormat = "0.00" };
            events_display_datagrid.Columns.Add(columnBusyTime);

            events_display_datagrid.ItemsSource = categorySummary;
        }

        public void DisplayCategoryAndMonthSummary(List<Dictionary<string, object>> monthAndCatSummary, List<Category> categories)
        {
            ClearDataGrid();

            DataGridTextColumn columnDates = new DataGridTextColumn();
            columnDates.Header = "Month";
            columnDates.Binding = new Binding("[Month]") { StringFormat = "dd/MM/yyyy" };
            Style styleSDT = new Style();
            styleSDT.Setters.Add(new Setter(TextBlock.TextAlignmentProperty,
            TextAlignment.Right));
            columnDates.CellStyle = styleSDT;
            events_display_datagrid.Columns.Add(columnDates);

            foreach (Category cat in categories)
            {
                DataGridTextColumn categoryColumn = new DataGridTextColumn();
                categoryColumn.Header = cat.Description;

                categoryColumn.Binding = new Binding($"[{cat.Description}]") { StringFormat = "0.00" };

                categoryColumn.CellStyle = styleSDT;
                events_display_datagrid.Columns.Add(categoryColumn);
            }

            DataGridTextColumn columnTotalTime = new DataGridTextColumn();
            columnTotalTime.Header = "Total Busy Time";
            columnTotalTime.Binding = new Binding("[TotalBusyTime]") { StringFormat = "0.00" };
            columnTotalTime.CellStyle = styleSDT;
            events_display_datagrid.Columns.Add(columnTotalTime);

            events_display_datagrid.ItemsSource = monthAndCatSummary;
        }




        private void UpdateEvent(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (_presenter == null)
            {
                DisplayErrorMessage("Please load a database file first.");
                return;
            }

            DataGrid grid = sender as DataGrid;
            if (grid.CurrentCell.Item == null || grid.CurrentCell.Item == CollectionView.NewItemPlaceholder)
            {
                return;
            }

            int eventId = (grid.CurrentCell.Item as EventDisplay).Id;

            EventUpdateWindow window = new EventUpdateWindow(_presenter, eventId);
            window.Owner = this;
            window.ShowDialog();



            DateTime? startDate = datePicker_start.SelectedDate == null ? null : (DateTime)datePicker_start.SelectedDate.Value.Date + TimeSpan.Parse(textBox_startTime.Text);
            DateTime? endDate = datePicker_end.SelectedDate == null ? null : (DateTime)datePicker_end.SelectedDate.Value.Date + TimeSpan.Parse(textBox_endTime.Text);
            Category? selectedCat = comboBox_categories.SelectedItem == null ? null : comboBox_categories.SelectedItem as Category;

            _presenter.FilterAndSummarize(startDate, endDate, selectedCat, chkbox_Cat.IsChecked.Value, chkbox_Month.IsChecked.Value);


        }

        public void RefreshDataGrid()
        {
            _presenter.CancelFilterByCategory();
        }
    }
}