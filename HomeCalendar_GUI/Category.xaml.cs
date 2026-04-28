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
    public partial class CategoryWindow : Window, CategoryViewInterface
    {
        private Presenter _presenter;
        public CategoryWindow(Presenter presenter)
        {
            InitializeComponent();
            _presenter = presenter;
            _presenter.SetCategoryView(this);
        }

        private void btn_AddCategory_Click(object sender, RoutedEventArgs e)
        {
            _presenter.AddCategory(txtbox_Description.Text, (Category.CategoryType)cmbox_CategoryType.SelectedItem);
        }

        public void LoadCategoryTypes(List<Category.CategoryType> categoryTypes)
        {
            cmbox_CategoryType.ItemsSource = categoryTypes;
        }

        public void DisplayErrorMessage(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public void DisplaySuccessMessage(string message)
        {
            MessageBox.Show(message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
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

        public void loadCategoryTypes()
        {
            // TODO.
        }
    }
}