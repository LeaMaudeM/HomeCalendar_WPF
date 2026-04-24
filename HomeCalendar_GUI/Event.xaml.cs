using Calendar;
using System;
using System.Collections.Generic;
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
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class EventWindow : Window, EventViewInterface
    {
        public EventWindow()
        {
            InitializeComponent();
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

        public void loadCategories(List<Categories> categories)
        {
            // TODO.
        }
    }
}
