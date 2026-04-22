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

        public CategoryWindow()
        {
            InitializeComponent();
            _presenter = new Presenter(this, @"C:\Users\2477548\source\repos\HomeCalendarAPI\TestHomeCalendarAPI\output_test.db", false);
            cmbox_CategoryType.ItemsSource = _presenter.LoadCategories();

        }

        private void cmbox_CategoryType_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            cmbox_CategoryType.IsDropDownOpen = true;

        }
    }
}