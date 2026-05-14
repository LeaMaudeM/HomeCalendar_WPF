using Calendar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeCalendar_GUI
{
    public interface EventUpdateViewInterface: EventViewInterface, BaseInterface
    {
        void LoadInfo(DateTime startTime, double duration, string details, Category cat);
    }
}
