using Calendar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeCalendar_GUI
{
    /// <summary>
    /// Interface for event views.
    /// Extends BaseInterface to include event UI updates.
    /// </summary>
    public interface EventViewInterface : BaseInterface
    {
        /// <summary>
        /// Loads and the categories in the view
        /// </summary>
        /// <param name="types">List of categories to populate</param>
        // void LoadCategories(List<Category> categories);
    }
}