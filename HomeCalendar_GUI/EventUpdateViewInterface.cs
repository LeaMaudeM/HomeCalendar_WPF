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
        /// <summary>
        /// Loads or initializes the event information with the provided details.
        /// </summary>
        /// <param name="startTime">The starting date and time of the event.</param>
        /// <param name="duration">The duration (in minutes) of the event.</param>
        /// <param name="details">A description or additional information about the event.</param>
        /// <param name="cat">The category associated with the event.</param>
        void LoadInfo(DateTime startTime, double duration, string details, Category cat);
    }
}
