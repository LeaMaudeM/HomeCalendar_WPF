using Calendar;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;

namespace HomeCalendar_GUI
{
    /// <summary>
    /// Window for adding a new calendar event
    /// 
    /// This window acts as the Event view
    /// Displays categories, lets users search and filter through them,
    /// and tells the presenter when a event should be created
    /// </summary>
    /// <example>
    /// <code>
    /// <![CDATA[
    /// Presenter presenter = new Presenter(mainView, "calendar.db", false);
    ///
    /// EventWindow window = new EventWindow(presenter);
    ///
    /// window.LoadCategories(new List<Category>
    /// {
    ///     new Category(1, "Workout", Category.CategoryType.Event),
    ///     new Category(2, "School", Category.CategoryType.Event),
    ///     new Category(3, "Shopping", Category.CategoryType.Event)
    /// });
    ///
    /// window.SearchText = "work";
    /// 
    /// window.DisplaySuccessMessage("Event created successfully");
    /// ]]>
    /// </code>
    /// </example>
    public partial class EventUpdateWindow : Window, EventUpdateViewInterface, INotifyPropertyChanged
    {
        private List<Category> _categories = null;

        private Presenter _presenter;
        /// <summary>
        /// Observable list of categories used to display all categories in the dropdown
        /// The list changes when users search for categories
        /// </summary>
        public ObservableCollection<Category> _filteredCategories { get; set; } = new ObservableCollection<Category>();

        private string _searchText;

        private bool _autoClose = false;

        /// <summary>
        /// Gets or sets the category search text
        /// 
        /// When the text changes, 
        /// the category dropdown is filtered for wether category descriptions contain the text
        /// 
        /// if no matches are found in the description an "Add new category" option is shown
        /// </summary>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// EventWindow window = new EventWindow(presenter);
        ///
        /// window.LoadCategories(new List<Category>
        /// {
        ///     new Category(1, "Workout", Category.CategoryType.Event),
        ///     new Category(2, "School", Category.CategoryType.Event),
        ///     new Category(3, "Shopping", Category.CategoryType.Event)
        /// });
        /// 
        /// window.SearchText = "work";
        /// ]]>
        /// </code>
        /// </example>
        public string SearchText
        {
            get
            {
                return _searchText;
            }
            set
            {
                if (_searchText == value) return;
                _searchText = value;

                bool isExactMatch = _categories.Any(c => c.Description == _searchText);

                if (isExactMatch) return;

                OnPropertyChanged();

                if (string.IsNullOrEmpty(_searchText))
                {
                    _filteredCategories.Clear();
                    foreach (var category in _categories)
                    {
                        _filteredCategories.Add(category);
                    }
                }
                else
                {
                    List<Category> filtered = _categories.Where(c => c.Description.ToLower().Contains(_searchText.ToLower())).ToList();
                    _filteredCategories.Clear();

                    if (filtered.Count == 0)
                    {
                        _filteredCategories.Add(new Category(-1, "Add a new Category", Category.CategoryType.Event));
                    }
                    else
                    {
                        foreach (var category in filtered)
                        {
                            _filteredCategories.Add(category);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets or sets the category list
        /// </summary>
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
        /// Creates the event window
        /// 
        /// sets the presenter,
        /// makes this window the event view,
        /// sets the DataContext so the xaml binds to this class
        /// </summary>
        /// <param name="presenter">Presenter used for event logic</param>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// Presenter presenter = new Presenter(mainView, "calendar.db", false);
        /// EventWindow window = new EventWindow(presenter);
        /// ]]>
        /// </code>
        /// </example>
        public EventUpdateWindow(Presenter presenter, int eventId)
        {
            InitializeComponent();
            _presenter = presenter;
            _presenter.SetEventUpdateView(this, eventId);
            this.DataContext = this;
        }

        public EventUpdateWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Loads the category list
        /// 
        /// adds an option that lets users create new categories,
        /// then copies all categories into the filtered category list so they appear in the dropdown
        /// </summary>
        /// <param name="categories">List of categories from the presenter</param>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// List<Category> categories = new List<Category>
        /// {
        ///     new Category(1, "Work", Category.CategoryType.Event),
        ///     new Category(2, "School", Category.CategoryType.Event)
        /// };
        ///
        /// EventWindow window = new EventWindow(presenter);
        /// window.LoadCategories(categories);
        /// ]]>
        /// </code>
        /// </example>
        public void LoadCategories(List<Category> categories)
        {
            _categories = categories;
            Categories.Add(new Category(-1, "Add a new category", Category.CategoryType.Event));

            _filteredCategories.Clear();
            foreach (Category cat in _categories)
            {
                _filteredCategories.Add(cat);
            }
        }

        /// <summary>
        /// Displays an error message to the user
        /// </summary>
        /// <param name="message">The error message to display</param>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// EventWindow window = new EventWindow(presenter);
        ///
        /// window.DisplayErrorMessage("Invalid input provided.");
        /// ]]>
        /// </code>
        /// </example>
        public void DisplayErrorMessage(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        /// <summary>
        /// Displays a success message to the user.
        /// </summary>
        /// <param name="message">The success message to display.</param>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// EventWindow window = new EventWindow(presenter);
        ///
        /// window.DisplaySuccessMessage("Event created successfully");
        /// ]]>
        /// </code>
        /// </example>
        public void DisplaySuccessMessage(string message)
        {
            MessageBox.Show(message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }


        private void cmbox_catDropdown_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbox_catDropdown.SelectedItem is Category)
            {
                Category selectedItem = cmbox_catDropdown.SelectedItem as Category;
                if (selectedItem.Id == -1 && cmbox_catDropdown.IsDropDownOpen)
                {
                    CategoryWindow categoryWindow = new CategoryWindow(_presenter);
                    categoryWindow.categoryMainGrid.Background = eventUpdateGrid.Background;
                    bool? result = categoryWindow.ShowDialog();
                    if (result == false)
                    {
                        cmbox_catDropdown.SelectedIndex = 0;
                    }
                }
            }
        }


        private void cmbox_catDropdown_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (_filteredCategories.Count() == 1 && _filteredCategories[0].Id == -1)
                {
                    CategoryWindow categoryWindow = new CategoryWindow(_presenter, cmbox_catDropdown.Text);
                    categoryWindow.categoryMainGrid.Background = eventUpdateGrid.Background;
                    bool? result = categoryWindow.ShowDialog();

                    if (result == false)
                    {
                        cmbox_catDropdown.SelectedIndex = 0;
                    }
                }
            }
        }

        private void cmbox_CategoryType_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            cmbox_catDropdown.IsDropDownOpen = true;
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            try
            {
                int hours = Convert.ToInt32(txtbox_startTime.Text.Split(":")[0] != "" ? txtbox_startTime.Text.Split(":")[0] : "0");
                int minutes = Convert.ToInt32(txtbox_startTime.Text.Split(":").Length == 1 ? "0" : txtbox_startTime.Text.Split(":")[1]);
                DateTime fullDateTime = new DateTime(dt_StartDate.SelectedDate.Value.Year, dt_StartDate.SelectedDate.Value.Month, dt_StartDate.SelectedDate.Value.Day, hours, minutes, 0);


                if (!_presenter.ChangesMadeOnEvent(fullDateTime, Convert.ToDouble(txtbox_Duration.Text), txtbox_Details.Text, cmbox_catDropdown.SelectedItem as Category))
                    return;
            }
            catch { }

            if (_autoClose)
                return;

            if (dt_StartDate.SelectedDate.HasValue || !string.IsNullOrEmpty(txtbox_Duration.Text) || !string.IsNullOrEmpty(txtbox_Details.Text) || cmbox_catDropdown.SelectedItem != null)
            {
                MessageBoxResult result = MessageBox.Show("You have unsaved changes. Are you sure you want to quit!", "Unsaved changes", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if(result == MessageBoxResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        private void btn_DeleteEvent_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to delete this event?", "Confirm delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if(result == MessageBoxResult.Yes)
            {
                _presenter.DeleteEvent();
                _autoClose = true;
                this.Close();
            }
        }

        private void btn_UpdateEvent_Click(object sender, RoutedEventArgs e)
        {
            _presenter.UpdateEvent(dt_StartDate.SelectedDate, txtbox_startTime.Text, cmbox_catDropdown.SelectedItem as Category, txtbox_Duration.Text, txtbox_Details.Text);
        }

        private void cancelEventBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        public void LoadInfo(DateTime startDateTime, double duration, string details, Category selectedCat)
        {
            dt_StartDate.SelectedDate = startDateTime;
            txtbox_startTime.Text = startDateTime.ToString("HH:mm");
            txtbox_Duration.Text = duration.ToString();
            txtbox_Details.Text = details;
            cmbox_catDropdown.SelectedItem = _filteredCategories.FirstOrDefault(c => c.Id == selectedCat.Id);

        }
    }
}
