using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Calendar;

namespace HomeCalendar_GUI
{
    internal class Presenter
    {
        private HomeCalendar _model;
        private BaseInterface _view;

        // TODO: Takes in the appropriate view and string containing path to file
        public Presenter(BaseInterface view, string filepath, bool newDB)
        {
            // TODO: This takes in a file path to initialize and load.
            _model = new HomeCalendar(filepath, newDB);
            _view = view;
            LoadCategories();
        }

        // Do these need verification? Do we throw errors in here? i dont remember

        public void AddEvent(DateTime startTime, int categoryID, double duration, string description)
        {
            try
            {
                _model.events.Add(startTime, categoryID, duration, description);
                DisplaySuccess("Event added successfully.");
            }
            catch (Exception e)
            {
                DisplayError(e.Message);
            }
        }

        public void AddCategory(string description, Calendar.Category.CategoryType type)
        {
            try
            {
                _model.categories.Add(description, type);
                DisplaySuccess("Category added successfully.");
            }
            catch (Exception e)
            {
                DisplayError(e.Message);
            }
        }

        private void DisplayError(string message)
        {
            // view.DisplayError(message);
        }

        private void DisplaySuccess(string message)
        {
            // view.DisplaySuccess(message);
        }

        private void LoadCategories()
        {
            // TODO: Send data / list of categories to dropdown, connect dropdown to data INSIDE view.
            if(_view is EventViewInterface eventView)
            {
                // Load the categories.
            }

            // Else, if the view is Main Window view, load the category Types.
        }
    }
}
