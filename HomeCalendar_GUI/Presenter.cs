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
        private EventUpdateViewInterface _viewUpdateEvent;
        private int _eventID;

        /// <summary>
        /// Initializes a new instance of the Presenter, sets up the model, and loads initial data into the home view.
        /// </summary>
        /// <param name="window">The home view interface used to display calendar data in a data grid.</param>
        /// <param name="path">The file path used to load calendar data from.</param>
        /// <param name="newFile">Indicates whether a new database should be created; default is false.</param>
        public Presenter(HomeViewInterface window, string path, bool newFile)
        {
            _model = new HomeCalendar(path, newFile);
            _viewHome = window;
            _viewHome.LoadCategories(_model.categories.List());
            _viewHome.DisplayDataGrid(_model.events.List(), _model.categories.List(), _model.GetCalendarItems(null, null, false, 1));
        }

        /// <summary>
        /// Adds a new event to the list of events after validating the provided date, time, category, duration, and description.
        /// </summary>
        /// <param name="startDate">The date on which the event will occur.</param>
        /// <param name="startTime">The start time of the event in HH:MM format.</param>
        /// <param name="category">The category assigned to the event.</param>
        /// <param name="eventDuration">The duration of the event, in minutes.</param>
        /// <param name="description">A description or details about the event.</param>
        /// <exception cref="Exception">Thrown when the validation fails (invalid date, time format, duration, or missing category).</exception>
        public void AddEvent(DateTime startDate, string startTime, Category category, string eventDuration, string description)
        {
            try
            {
                if (startDate == null)
                {
                    throw new Exception("Please select a date.");
                }

                if (startTime.Split(":").Length != 2)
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
            }
            catch (Exception e)
            {
                DisplayError(e.Message, _viewEvent);
            }
        }

        /// <summary>
        /// Updates an existing event with new date, time, category, duration (in minutes), and details after validating the input.
        /// </summary>
        /// <param name="startDate">The selected date of the event.</param>
        /// <param name="startTime">The start time of the event in HH:MM format.</param>
        /// <param name="category">The category assigned to the event.</param>
        /// <param name="eventDuration">The duration in minutes of the event.</param>
        /// <param name="newDetails">The updated event description or details.</param>
        /// <exception cref="Exception">Thrown whe input validation fails (invalid date, time format, or duration).</exception>
        public void UpdateEvent(DateTime? startDate, string startTime, Category category, string eventDuration, string newDetails)
        {
            try
            {
                if (startDate == null)
                {
                    throw new Exception("Please select a date.");
                }

                if (startTime.Split(":").Length != 2)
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

                DateTime finalDate = new DateTime(startDate.Value.Year, startDate.Value.Month, startDate.Value.Day, int.Parse(startTime.Split(":")[0]), int.Parse(startTime.Split(":")[1]), 0);

                _model.events.UpdateProperties(_eventID, finalDate, category.Id, double.Parse(eventDuration), newDetails);
                _viewHome.RefreshDataGrid();
                DisplaySuccess("Event added successfully.");
            }
            catch (Exception e)
            {
                DisplayError(e.Message, _viewUpdateEvent);
            }
        }

        /// <summary>
        /// Deletes the currently selected event (no param) and refreshes the home view data grid.
        /// </summary>
        /// <remarks>Displays a message if an error is being thrown while trying to delete the event.</remarks>
        public void DeleteEvent()
        {
            try
            {
                _model.events.Delete(_eventID);
                _viewHome.RefreshDataGrid();
                DisplaySuccess("Event deleted successfully.", _viewEvent);
            }
            catch (Exception e)
            {
                DisplayError(e.Message, _viewEvent);
            }
        }

        /// <summary>
        /// Adds a new category to the list of categories after validating the input and updates all views displaying them.
        /// </summary>
        /// <param name="description">The text description of the category to be added.</param>
        /// <param name="type">The selected category type.</param>
        /// <exception cref="ArgumentException">Thrown when the description is empty, null, invalid, or already existing.</exception>
        /// <remarks>Also ensures that duplicate categories are not created and updates all relevant views when the list is being added to.</remarks>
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
                if (_viewEvent != null)
                    LoadCategories(_viewEvent);
                if (_viewUpdateEvent != null)
                    LoadCategories(_viewUpdateEvent);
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

        /// <summary>
        /// Loads all categories from the model and sends them to the event view.
        /// </summary>
        /// <param name="view">The event view interface that will receive and display the list of categories.</param>
        /// <exception cref="Exception">Thrown when an error occurs while retrieving or sending category data to the view.</exception>
        public void LoadCategories(EventViewInterface view)
        {
            try
            {
                view.LoadCategories(_model.categories.List());
            }
            catch (Exception e)
            {
                throw new Exception("Error occured when loading data: \n" + e.Message);
            }
        }

        /// <summary>
        /// Loads an event's information from the model and sends it to the update view for display and editing.
        /// </summary>
        /// <param name="eventId">The unique identifier of the event to load.</param>
        public void LoadEventInfo(int eventId)
        {
            Event eventToLoad = _model.events.GetEventFromId(eventId);
            Category eventCat = _model.categories.GetCategoryFromId(eventToLoad.Category);
            _viewUpdateEvent.LoadInfo(eventToLoad.StartDateTime, eventToLoad.DurationInMinutes, eventToLoad.Details, eventCat);
            _eventID = eventId;
        }

        /// <summary>
        /// Determines wether any changes have been made to an event compared to its original values.
        /// </summary>
        /// <param name="startDateTime">The updated start date and time to compare.</param>
        /// <param name="duration">The updated duration (in minutes) to compare.</param>
        /// <param name="details">The updated event details to compare.</param>
        /// <param name="selectedCat">The updated category selected for the event.</param>
        /// <returns>True if any of the provided value differ from the original event data. Otherwise, it returns false.</returns>
        public bool ChangesMadeOnEvent(DateTime startDateTime, double duration, string details, Category selectedCat)
        {
            Event originalEvent = _model.events.GetEventFromId(_eventID);
            if (originalEvent.StartDateTime != startDateTime || originalEvent.DurationInMinutes != duration || originalEvent.Details != details || originalEvent.Category != selectedCat.Id)
                return true;
            return false;
        }

        /// <summary>
        /// Loads all category types from the CategoryType enum and sends them to the category view.
        /// </summary>
        public void LoadCategoryTypes()
        {
            _viewCategory.LoadCategoryTypes(Enum.GetValues<Category.CategoryType>().ToList());
        }

        /// <summary>
        /// Sets the event view interface and loads currently available categories into the view.
        /// </summary>
        /// <param name="eventView">The view interface responsible for displaying and managing event data.</param>
        public void SetEventView(EventViewInterface eventView)
        {
            _viewEvent = eventView;
            LoadCategories(eventView);
        }

        /// <summary>
        /// Sets the event update view interface, loads current categories, and populates the view with the selected event information.
        /// </summary>
        /// <param name="eventUpdateView">The view interface used to update on an existing event.</param>
        /// <param name="eventId">The unique identifier of the event to load into the update view.</param>
        public void SetEventUpdateView(EventUpdateViewInterface eventUpdateView, int eventId)
        {
            _viewUpdateEvent = eventUpdateView;
            LoadCategories(eventUpdateView);
            LoadEventInfo(eventId);
        }

        /// <summary>
        /// Sets the category view interface, and loads all the predefined category types.
        /// </summary>
        /// <param name="categoryView">The view interface responsible for displaying and managing category data.</param>
        public void SetCategoryView(CategoryViewInterface categoryView)
        {
            _viewCategory = categoryView;
            LoadCategoryTypes();
        }

        /// <summary>
        /// Handles getting the necessary data for filtering or summarizing calendar information from the end-user's inputs. Also handles calling the appropriate method in the home view via the home view interface
        /// </summary>
        /// <param name="filterStartTime">The start time and date to filter from. If no time or date is provided, the start filter will be null and thus ignored</param>
        /// <param name="filterEndTime">The end time and date to filter till. If no time or date is provided, the end filter will be null and thus ignored</param>
        /// <param name="filterCat">The category to filter with. If no category is provided, the filter category will be null and thus ignored</param>
        /// <param name="summaryCat">If true, summarizes the information by category instead of displaying/filtering it. If false, proceeds with the other options</param>
        /// <param name="summaryMonth">If true, summarizes the information by month instead of displaying/filtering it. If false, proceeds with the other options</param>
        /// <remarks>If both summaryCat and summaryMonth are true, then the summary will be by both month and categories</remarks>
        public void FilterAndSummarize(DateTime? filterStartTime, DateTime? filterEndTime, Category? filterCat, bool summaryCat, bool summaryMonth)
        {
            if (summaryCat == true || summaryMonth)
            {
                if (summaryMonth == true)
                {
                    //cat and month summary
                    if (summaryCat == true)
                    {
                        DateTime? endOfDay = filterEndTime != null ? filterEndTime.Value.Date.AddDays(1).AddTicks(-1) : null;
                        List<Dictionary<string, object>> catAndMonthSummary;
                        catAndMonthSummary = _model.GetCalendarDictionaryByCategoryAndMonth(filterStartTime, endOfDay, false, 0);
                        _viewHome.DisplayCategoryAndMonthSummary(catAndMonthSummary, _model.categories.List());

                    }
                    //Month summary
                    else
                    {
                        DateTime? endOfDay = filterEndTime != null ? filterEndTime.Value.Date.AddDays(1).AddTicks(-1) : null;
                        List<CalendarItemsByMonth> monthSummary = _model.GetCalendarItemsByMonth(filterStartTime, endOfDay, false, 0);
                        _viewHome.DisplayMonthSummary(monthSummary);
                    }
                }
                //Cat summary
                else
                {
                    List<CalendarItemsByCategory> categorySummary;
                    categorySummary = _model.GetCalendarItemsByCategory(null, null, false, 0);
                    foreach (Category cats in _model.categories.List())
                    {
                        if (!categorySummary.Any(item => item.Category == cats.Description))
                        {
                            categorySummary.Add(new CalendarItemsByCategory { Items=null, Category=cats.Description, TotalBusyTime=0 });
                        }
                    }

                    _viewHome.DisplayCategorySummary(categorySummary);

                }
            }
            else
            {
                if (filterEndTime == null && filterStartTime == null && filterCat == null)
                {
                    List<CalendarItem> allItems = _model.GetCalendarItems(null, null, false, 0);
                    _viewHome.DisplayDataGrid(_model.events.List(), _model.categories.List(), allItems);
                    return;
                }

                DateTime? endOfDay = filterEndTime != null ? filterEndTime.Value.Date.AddDays(1).AddTicks(-1) : null;
                List<Event> filteredEvents = new List<Event>();
                List<CalendarItem> filteredItems = null;

                foreach (Event e in _model.events.List())
                {
                    if (filterCat != null)
                    {
                        if (filterStartTime == null && endOfDay == null)
                        {
                            if (e.Category == filterCat.Id)
                            {
                                filteredEvents.Add(e);
                            }
                        }
                        else
                        {
                            if (endOfDay == null)
                            {
                                if (e.StartDateTime >= filterStartTime && e.Category == filterCat.Id)
                                {
                                    filteredEvents.Add(e);
                                }
                            }
                            else if (filterStartTime == null)
                            {
                                if (e.StartDateTime <= endOfDay && e.Category == filterCat.Id)
                                {
                                    filteredEvents.Add(e);
                                }
                            }
                            else
                            {
                                if (e.StartDateTime >= filterStartTime && e.StartDateTime <= endOfDay && e.Category == filterCat.Id)
                                {
                                    filteredEvents.Add(e);
                                }
                            }
                        }

                        filteredItems = _model.GetCalendarItems(filterStartTime, filterEndTime, true, filterCat.Id);
                    }
                    else
                    {

                        if (endOfDay == null)
                        {
                            if (e.StartDateTime >= filterStartTime.Value)
                            {
                                filteredEvents.Add(e);
                            }
                        }
                        else if (filterStartTime == null)
                        {
                            if (e.StartDateTime <= endOfDay)
                            {
                                filteredEvents.Add(e);
                            }
                        }
                        else
                        {
                            if (e.StartDateTime >= filterStartTime.Value && e.StartDateTime <= endOfDay)
                            {
                                filteredEvents.Add(e);
                            }
                        }

                        filteredItems = _model.GetCalendarItems(filterStartTime, filterEndTime, false, 0);

                    }

                }
                _viewHome.DisplayDataGrid(filteredEvents, _model.categories.List(), filteredItems);
            }
        }

        /// <summary>
        /// Clears the display of the datagrid when removing the filter by category checkbox
        /// </summary>
        public void CancelFilterByCategory()
        {
            _viewHome.DisplayDataGrid(_model.events.List(), _model.categories.List(), _model.GetCalendarItems(null, null, false, 1));
        }
    }
}
