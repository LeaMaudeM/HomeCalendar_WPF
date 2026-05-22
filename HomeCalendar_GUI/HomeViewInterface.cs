using Calendar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeCalendar_GUI
{
    public interface HomeViewInterface : BaseInterface
    {
        /// <summary>
        /// Displays and populates the datagrid with the events, plus some categories and calendar items extra details.
        /// </summary>
        /// <param name="events">The list of events to display in the datagrid.</param>
        /// <param name="categories">The list of categories associated with the events.</param>
        /// <param name="calendarItems">The list of calendar items used to provide additional data to each event, enriching the datagrid display.</param>
        void DisplayDataGrid(List<Event> events, List<Category> categories, List<CalendarItem> calendarItems);

        /// <summary>
        /// Clears all items and content from the datagrid, leaving it empty.
        /// </summary>

        void DisplayMonthSummary(List<CalendarItemsByMonth> monthSummary);

        void DisplayCategorySummary(List<CalendarItemsByCategory> categorySummary);

        void DisplayCategoryAndMonthSummary(List<Dictionary<string, object>> monthAndCatSummary, List<Category> categories);

        void ClearDataGrid();

        /// <summary>
        /// Refreshes the data grid by reloading its current data and updating the display.
        /// </summary>
        void RefreshDataGrid();
    }
}