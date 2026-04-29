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

        public CategoryWindow(Presenter presenter, string categoryDescription)
        {
            InitializeComponent();
            _presenter = presenter;
            _presenter.SetCategoryView(this);
            txtbox_Description.Text = categoryDescription;

            txtbox_Description.Text = categoryDescription;
            txtbox_Description.Foreground = Brushes.Black;

        }

        private void txtbox_Description_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtbox_Description.Text == "Enter category description")
            {
                txtbox_Description.Text = "";
                txtbox_Description.Foreground = Brushes.Black;
            }
        }

        private void txtbox_Description_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtbox_Description.Text))
            {
                txtbox_Description.Text = "Enter category description";
                txtbox_Description.Foreground = Brushes.Gray;
            }
        }

        private void btn_AddCategory_Click(object sender, RoutedEventArgs e)
        {
            _presenter.AddCategory(txtbox_Description.Text, (Category.CategoryType?)cmbox_CategoryType.SelectedItem);
            this.Close();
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

        private void Window_Closing(object sender, CancelEventArgs e)
        {

            if ((!string.IsNullOrEmpty(txtbox_Description.Text) && txtbox_Description.Text != "Enter category description") || cmbox_CategoryType.SelectedItem != null)
            {
                MessageBoxResult result = MessageBox.Show("You have unsaved changes. Are you sure you want to quit!", "Unsaved changes", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

    }
}