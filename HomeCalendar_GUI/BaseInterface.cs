using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeCalendar_GUI
{
    public interface BaseInterface
    {
        void DisplayErrorMessage(string message);
        void DisplaySuccessMessage(string message);
    }
}