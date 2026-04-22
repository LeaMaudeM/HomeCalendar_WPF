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
        private CategoryWindow _view;

        public Presenter(CategoryWindow window, string path, bool cond)
        {
            _model = new HomeCalendar(path, cond);
            _view = window;
        }

        //Do these need verification? Do we throw errors in here? i dont remember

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

        public List<Category> LoadCategories()
        {
            return _model.categories.List();
        }

        public void SetupCategories()
        {
            _view._originalCategories = LoadCategories();
        }
    }
}
