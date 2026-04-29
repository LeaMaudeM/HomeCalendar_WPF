using Calendar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeCalendar_GUI
{
    /// <summary>
    /// Interface for category views
    /// Extends BaseInterface to include category updates.
    /// </summary>
    public interface CategoryViewInterface : BaseInterface
    {
        /// <summary>
        /// Loads and shows the category types in the view
        /// Used to populate a combobox for selecting category types
        /// </summary>
        /// <param name="types">List of category types to show</param>
        void LoadCategoryTypes(List<Category.CategoryType> types);
    }
}
