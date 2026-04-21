using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeCalendar_GUI
{
    interface CategoryViewInterface
    {
        void loadCategoryTypes();
        void displayErrorMessage(string message);
        void displaySuccessMessage(string message);
    }
}
