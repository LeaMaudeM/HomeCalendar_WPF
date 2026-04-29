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
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class EventWindow : Window, EventViewInterface, INotifyPropertyChanged
    {
        private List<Category> _categories = null;
        private Presenter _presenter;

        public ObservableCollection<Category> _filteredCategories { get; set; } = new ObservableCollection<Category>();
        
        private string _searchText;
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



        public EventWindow(Presenter presenter)
        {
            InitializeComponent();
            _presenter = presenter;
            _presenter.SetEventView(this);
            this.DataContext = this;
        }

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

        public void DisplayErrorMessage(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public void DisplaySuccessMessage(string message)
        {
            MessageBox.Show(message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btn_AddEvent_Click(object sender, RoutedEventArgs e)
        {
            DateTime startDate = dt_StartDate.DisplayDate;
            string eventDetails = txtbox_Details.Text;
            string duration = txtbox_Duration.Text;
            Category? selectedCat = cmbox_catDropdown.SelectedItem as Category;
            string time = txtbox_startTime.Text;
            _presenter.AddEvent(startDate, time, selectedCat, duration, eventDetails);
        }

        private void cmbox_catDropdown_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbox_catDropdown.SelectedItem is Category)
            {
                Category selectedItem = cmbox_catDropdown.SelectedItem as Category;
                if (selectedItem.Id == -1 && cmbox_catDropdown.IsDropDownOpen)
                {
                    CategoryWindow categoryWindow = new CategoryWindow(_presenter);
                    categoryWindow.categoryMainGrid.Background = eventMainGrid.Background;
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
                    categoryWindow.categoryMainGrid.Background = eventMainGrid.Background;
                    bool? result = categoryWindow.ShowDialog();

                    if (result == false)
                    {
                        cmbox_catDropdown.SelectedIndex = 0;
                    }
                }
            }
        }

        private void cancelEventBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }


        private void saveEventBtn_Click(object sender, RoutedEventArgs e)
        {
            _presenter.AddEvent(dt_StartDate.SelectedDate.Value, txtbox_startTime.Text, cmbox_catDropdown.SelectedItem as Category, txtbox_Duration.Text, txtbox_Details.Text);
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

        private void btn_CancelEvent_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            if(dt_StartDate.SelectedDate.HasValue || !string.IsNullOrEmpty(txtbox_Duration.Text) || !string.IsNullOrEmpty(txtbox_Details.Text) || cmbox_catDropdown.SelectedItem != null)
            {
                MessageBoxResult result = MessageBox.Show("You have unsaved changes. Are you sure you want to quit!", "Unsaved changes", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if(result == MessageBoxResult.No)
                {
                    e.Cancel = true;
                }
            }
        }
    }
}
