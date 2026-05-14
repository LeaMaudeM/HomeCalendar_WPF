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
    /// Window used to create a new category
    /// 
    /// This is the category view,
    /// allows the user to enter a category description,
    /// select a category type, and send information to the presenter
    /// </summary>
    /// /// <example>
    /// <code>
    /// <![CDATA[
    /// Presenter presenter = new Presenter(mainView, "calendar.db", false);
    ///
    /// CategoryWindow window = new CategoryWindow(presenter);
    ///
    /// window.LoadCategoryTypes(new List<Category.CategoryType>
    /// {
    ///     Category.CategoryType.Event,
    ///     Category.CategoryType.Task
    /// });
    ///
    /// window.DisplaySuccessMessage("Category window opened successfully.");
    /// window.ShowDialog();
    /// ]]>
    /// </code>
    /// </example>
    public partial class CategoryWindow : Window, CategoryViewInterface
    {
        private Presenter _presenter;
        /// <summary>
        /// Constructor for the CategoryWindow
        /// 
        /// Initializes the window and makes this the category view in the presenter
        /// </summary>
        /// <param name="presenter">Presenter used for category logic</param>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// Presenter presenter = new Presenter(mainView, "calendar.db", false);
        ///
        /// CategoryWindow window = new CategoryWindow(presenter);
        ///
        /// window.ShowDialog();
        /// ]]>
        /// </code>
        /// </example>
        public CategoryWindow(Presenter presenter)
        {
            InitializeComponent();
            _presenter = presenter;
            _presenter.SetCategoryView(this);
        }

        /// <summary>
        /// Constructor for the CategoryWindow
        /// 
        /// Initializes the window and makes this the category view in the presenter,
        /// This is used when a category description is passed from another window
        /// </summary>
        /// <param name="presenter">Presenter used for category logic</param>
        /// <param name="categoryDescription">Initial description for the textbox</param>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// Presenter presenter = new Presenter(mainView, "calendar.db", false);
        ///
        /// CategoryWindow window = new CategoryWindow(presenter, "Workout");
        ///
        /// // The description textbox starts with "Workout"
        /// window.ShowDialog();
        /// ]]>
        /// </code>
        /// </example>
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
        }

        /// <summary>
        /// Loads the available category types into the dropdown
        /// 
        /// Called by the presenter when category types are ready
        /// </summary>
        /// <param name="categoryTypes">List of category types</param>
        /// /// <example>
        /// <code>
        /// <![CDATA[
        /// CategoryWindow window = new CategoryWindow(presenter);
        ///
        /// window.LoadCategoryTypes(new List<Category.CategoryType>
        /// {
        ///     Category.CategoryType.Event,
        ///     Category.CategoryType.Task
        /// });
        /// ]]>
        /// </code>
        /// </example>
        public void LoadCategoryTypes(List<Category.CategoryType> categoryTypes)
        {
            cmbox_CategoryType.ItemsSource = categoryTypes;
        }

        public void LoadCategories(List<Category> categories)
        {

        }

        /// <summary>
        /// Displays an error message to the user
        /// </summary>
        /// <param name="message">The error message to display</param>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// CategoryWindow window = new CategoryWindow(presenter);
        ///
        /// window.DisplayErrorMessage("Please enter a category description");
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
        /// <param name="message">The success message to display.</param
        /// /// <example>
        /// <code>
        /// <![CDATA[
        /// CategoryWindow window = new CategoryWindow(presenter);
        ///
        /// window.DisplaySuccessMessage("Category added successfully.");
        /// ]]>
        /// </code>
        /// </example>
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

        public void DisplayDataGrid(List<Event> events)
        {
            // No implementation.
        }
    }
}