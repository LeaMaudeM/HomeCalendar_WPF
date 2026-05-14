using Calendar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeCalendar_GUI
{
    /// <summary>
    /// Base interface for all views in the app
    /// Gives common methods for showing user feedback messages (success and error)
    /// </summary>
    public interface BaseInterface
    {
        /// <summary>
        /// Displays a error message for the user
        /// Used for failures, invalid input, or any unexpected errors
        /// </summary>
        /// <param name="message">The error message to display</param>
        void DisplayErrorMessage(string message);
        /// <summary>
        /// Displays a success message for the user
        /// Used for success or positive feedback
        /// </summary>
        /// <param name="message">The success message to display</param>
        void DisplaySuccessMessage(string message);

        /// <summary>
        /// Loads and the categories in the view
        /// </summary>
        /// <param name="types">List of categories to populate</param>
        void LoadCategories(List<Category> categories);

        void DisplayDataGrid(List<Event> events);
    }
}