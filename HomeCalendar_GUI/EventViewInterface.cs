using Calendar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeCalendar_GUI
{
    interface EventViewInterface
    {
        void loadCategories(List<Categories> categories);
        void displayErrorMessage(string message);
        void displaySuccessMessage(string message);
    }
}