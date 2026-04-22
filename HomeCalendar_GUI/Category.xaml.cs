using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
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
        public ObservableCollection<string> tempItems { get; set; }

        public CategoryWindow()
        {
            tempItems = new ObservableCollection<string>();
            InitializeComponent();
            cmbox_CategoryType.ItemsSource = tempItems;

        }

        private void cmbox_CategoryType_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            cmbox_CategoryType.IsDropDownOpen = true;

        }
    }
}