using Calendar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeCalendar_GUI
{
    interface EventViewInterface : BaseInterface
    {
        void loadCategories(List<Categories> categories);
    }
}