using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeCalendar_GUI
{
    interface HomeViewInterface
    {
        void loadNewFile();
        void loadLastFile();
        void updateCurrentFileName(string filename);
        void displayErrorMessage(string message);
        void displaySuccessMessage(string message);
    }
}
