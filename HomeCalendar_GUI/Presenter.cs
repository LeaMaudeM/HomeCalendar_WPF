using Calendar;
using System.Collections.ObjectModel;

namespace HomeCalendar_GUI
{
    public class Presenter
    {
        private HomeCalendar _model;
        private HomeViewInterface _viewHome;
        private EventViewInterface _viewEvent;
        private CategoryViewInterface _viewCategory;

        public Presenter(HomeViewInterface window, string path, bool newFile)
        {
            _model = new HomeCalendar(path, newFile);
            _viewHome = window;
            _viewHome.LoadCategories(_model.categories.List());
            _viewHome.DisplayDataGrid(_model.events.List(), _model.categories.List());
        }

        public void AddEvent(DateTime startDate, string startTime, Category category, string eventDuration, string description)
        {
            try
            {
                if (startDate == null)
                {
                    throw new Exception("Please select a date.");
                }

                if(startTime.Split(":").Length != 2)
                {
                    throw new Exception("Time must be provided along the following format: HH:MM");
                }
                else
                {
                    if (int.Parse(startTime.Split(":")[0]) <= 0 || int.Parse(startTime.Split(":")[0]) > 24)
                    {
                        throw new Exception("Hours must be between 1 and 24.");
                    }
                    if (int.Parse(startTime.Split(":")[1]) < 0 || int.Parse(startTime.Split(":")[1]) > 59)
                    {
                        throw new Exception("Minutes must be between 0 and 59.");
                    }
                }

                if (double.Parse(eventDuration) < 0)
                {
                    throw new Exception("Duration must be a valid number.");
                }


                if (category == null)
                {
                    throw new Exception("Select a category before creating an event");
                }

                DateTime finalDate = new DateTime(startDate.Year, startDate.Month, startDate.Day, int.Parse(startTime.Split(":")[0]), int.Parse(startTime.Split(":")[1]), 0);


                _model.events.Add(finalDate, category.Id, double.Parse(eventDuration), description);
                DisplaySuccess("Event added successfully.");
                Console.WriteLine(_model.events.List());
            }
            catch (Exception e)
            {
                DisplayError(e.Message, _viewEvent);
            }
        }

        public void AddCategory(string description, Calendar.Category.CategoryType? type)
        {
            try
            {
                if (string.IsNullOrEmpty(description))
                    throw new ArgumentException("Category description cannot be empty", nameof(description));


                if (description == "Enter category description")
                    throw new Exception("Please add a category description");

                if (type == null)
                    throw new Exception("Please select a category type");

                if (_model.categories.List().Any(c => c.Description.Equals(description, StringComparison.OrdinalIgnoreCase)))
                    throw new Exception("A category with this description already exists. Please choose a different description.");

                _model.categories.Add(description, type.Value - 1);
                DisplaySuccess("Category added successfully.", _viewCategory);
                LoadCategories();
            }
            catch (Exception e)
            {
                DisplayError(e.Message, _viewCategory);
            }
        }

        private void DisplayError(string message, BaseInterface view = null)
        {
            if (view != null)
            {
                view.DisplayErrorMessage(message);
            }
            else if (_viewCategory != null)
            {
                _viewCategory.DisplayErrorMessage(message);
            }
            else if (_viewEvent != null)
            {
                _viewEvent.DisplayErrorMessage(message);
            }
            else
            {
                _viewHome.DisplayErrorMessage(message);
            }
        }

        private void DisplaySuccess(string message, BaseInterface view = null)
        {
            if (view != null)
            {
                view.DisplaySuccessMessage(message);
            }
            else if (_viewCategory != null)
            {
                _viewCategory.DisplaySuccessMessage(message);
            }
            else if (_viewEvent != null)
            {
                _viewEvent.DisplaySuccessMessage(message);
            }
            else
            {
                _viewHome.DisplaySuccessMessage(message);
            }
        }

        public void LoadCategories()
        {
            try
            {
                _viewEvent.LoadCategories(_model.categories.List());
                _viewHome.LoadCategories(_model.categories.List());
            }
            catch (Exception e)
            {
                throw new Exception("Error occured when loading data: \n" + e.Message);
            }
        }

        public void LoadCategoryTypes()
        {
            _viewCategory.LoadCategoryTypes(Enum.GetValues<Category.CategoryType>().ToList());
        }

        public void SetEventView(EventViewInterface eventView)
        {
            _viewEvent = eventView;
            LoadCategories();
        }

        public void SetCategoryView(CategoryViewInterface categoryView)
        {
            _viewCategory = categoryView;
            LoadCategoryTypes();
        }

        public void CancelFilterByCategory()
        {
            _viewHome.DisplayDataGrid(_model.events.List(), _model.categories.List());
        }

        public void FilterByCategory(Category category)
        {
            List<Event> filteredEvents = new List<Event>();
            foreach(Event e in _model.events.List())
            {
                if (e.Category == category.Id)
                {
                    filteredEvents.Add(e);
                }
            }

            _viewHome.DisplayDataGrid(filteredEvents, _model.categories.List());
        }

        public void FilterByDate(DateTime start, DateTime end)
        {
            DateTime endOfDay = end.Date.AddDays(1).AddTicks(-1);
            List<Event> filteredEvents = new List<Event>();

            foreach(Event e in _model.events.List())
            {
                if (e.StartDateTime >= start && e.StartDateTime <= endOfDay)
                {
                    filteredEvents.Add(e);
                }
            }

            _viewHome.DisplayDataGrid(filteredEvents, _model.categories.List());
        }

        public void FilterByCategoryAndMonth(string categoryNameAndMonth)
        {

        }

        public void SummaryView(bool? monthCheck, bool? catCheck)
        {
            if (catCheck == false && monthCheck == false)
            {
                _viewHome.DisplayDataGrid(_model.events.List(), _model.categories.List());
            }
            else if (catCheck == true && monthCheck == false)
            {
                _viewHome.ClearDataGrid();
            }
            else if (catCheck == false && monthCheck == true)
            {
                _viewHome.ClearDataGrid();

            }
            else if (catCheck == true && monthCheck == true)
            {
                _viewHome.ClearDataGrid();
            }
        }
    }
}
