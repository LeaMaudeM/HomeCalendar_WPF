using Calendar;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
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

namespace HomeCalendar_GUI
{
    /// <summary>
    /// Interaction logic for Category.xaml
    /// </summary>
    public partial class CategoryWindow : Window
    {
        private Presenter _presenter;
        public List<Category> _originalCategories;
        private ObservableCollection<Category> _filteredCategories;
        private string test;
        public string searchText
        {
            get
            {
                return test;
            }
            set
            {
                if (test == value) return;
                test = value;

                bool isExactMatch = _originalCategories.Any(c => c.Description == test);

                if (isExactMatch) return;

                OnPropertyChanged();

                if (string.IsNullOrEmpty(test))
                {
                    _filteredCategories.Clear();
                    foreach (var category in _originalCategories)
                    {
                        _filteredCategories.Add(category);
                    }
                }
                else
                {
                    List<Category> filtered = _originalCategories.Where(c => c.Description.ToLower().Contains(test.ToLower())).ToList();
                    _filteredCategories.Clear();
                    
                    if(filtered.Count == 0)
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

        public CategoryWindow()
        {
            InitializeComponent();
            _presenter = new Presenter(this, @"C:\Users\2477548\source\repos\HomeCalendarAPI\TestHomeCalendarAPI\output_test.db", false);
            _presenter.SetupCategories();
            _filteredCategories = new ObservableCollection<Category>(_originalCategories);
            cmbox_CategoryType.ItemsSource = _filteredCategories;
            cmbox_CategoryType.Text = searchText;
            this.DataContext = this;
        }

        private void cmbox_CategoryType_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            cmbox_CategoryType.IsDropDownOpen = true;
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}