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
        void DisplayDataGrid(List<Event> events, List<Category> categories, List<CalendarItem> calendarItems);

        void DisplayMonthSummary(List<CalendarItemsByMonth> monthSummary);

        void DisplayCategorySummary(List<CalendarItemsByCategory> categorySummary);

        void DisplayCategoryAndMonthSummary(List<Dictionary<string, object>> monthAndCatSummary, List<Category> categories);

        void ClearDataGrid();
        void RefreshDataGrid();
    }
}