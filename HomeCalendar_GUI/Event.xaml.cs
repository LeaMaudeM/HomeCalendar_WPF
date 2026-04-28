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
    public partial class EventWindow : Window, EventViewInterface
    {
        private List<Category> _categories = null;
        private Presenter _presenter;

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
        }

        public void LoadCategories(List<Category> categories)
        {
            _categories = categories;
            cmbox_catDropdown.ItemsSource = Categories;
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

            _presenter.AddEvent(startDate, selectedCat, duration, eventDetails);
        }
    }
}
