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

        public Presenter(HomeViewInterface window, string path, bool newFile)
        {
            _model = new HomeCalendar(path, newFile);
            _viewHome = window;
            _viewHome.LoadCategories(_model.categories.List());
            _viewHome.DisplayDataGrid(_model.events.List(), _model.categories.List(), _model.GetCalendarItems(null, null, false, 1));
        }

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

        public void LoadEventInfo(int eventId)
        {
            Event eventToLoad = _model.events.GetEventFromId(eventId);
            Category eventCat = _model.categories.GetCategoryFromId(eventToLoad.Category);
            _viewUpdateEvent.LoadInfo(eventToLoad.StartDateTime, eventToLoad.DurationInMinutes, eventToLoad.Details, eventCat);
            _eventID = eventId;
        }

        public bool ChangesMadeOnEvent(DateTime startDateTime, double duration, string details, Category selectedCat)
        {
            Event originalEvent = _model.events.GetEventFromId(_eventID);
            if (originalEvent.StartDateTime != startDateTime || originalEvent.DurationInMinutes != duration || originalEvent.Details != details || originalEvent.Category != selectedCat.Id)
                return true;
            return false;
        }

        public void LoadCategoryTypes()
        {
            _viewCategory.LoadCategoryTypes(Enum.GetValues<Category.CategoryType>().ToList());
        }

        public void SetEventView(EventViewInterface eventView)
        {
            _viewEvent = eventView;
            LoadCategories(eventView);
        }

        public void SetEventUpdateView(EventUpdateViewInterface eventUpdateView, int eventId)
        {
            _viewUpdateEvent = eventUpdateView;
            LoadCategories(eventUpdateView);
            LoadEventInfo(eventId);
        }

        public void SetCategoryView(CategoryViewInterface categoryView)
        {
            _viewCategory = categoryView;
            LoadCategoryTypes();
        }

        public void FilterAndSummarize(DateTime? filterStartTime, DateTime? filterEndTime, Category? filterCat, bool summaryCat, bool summaryMonth)
        {
            if (summaryCat == true)
            {
                if (summaryMonth == true)
                {

                }
                else
                {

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

            //if(filterCat != null)
            //{
            //    //get data from month and category
            //    if(filterStartTime != null || filterEndTime != null)
            //    {
            //        _viewHome.ClearDataGrid();
            //    }
            //    //get data from only category
            //    else
            //    {
            //        List<Event> filteredEvents = new List<Event>();
            //        foreach (Event e in _model.events.List())
            //        {
            //            if (e.Category == filterCat.Id)
            //            {
            //                filteredEvents.Add(e);
            //            }
            //        }

            //        List<CalendarItem> filteredItems = _model.GetCalendarItems(null, null, true, filterCat.Id);

            //        _viewHome.DisplayDataGrid(filteredEvents, _model.categories.List(), filteredItems);
            //    }
            //}

            //else
            //{
            //    //Display all
            //    if (filterStartTime == null && filterEndTime == null)
            //    {
            //        List<CalendarItem> allItems = _model.GetCalendarItems(null, null, false, 0);

            //        _viewHome.DisplayDataGrid(_model.events.List(), _model.categories.List(), allItems);
            //    }
            //    //Get data from only date
            //    else
            //    {
            //        if(filterStartTime != null)
            //        {
            //            if(filterEndTime != null)
            //            {
            //                DateTime endOfDay = filterEndTime.Value.Date.AddDays(1).AddTicks(-1);

            //                foreach (Event e in _model.events.List())
            //                {

            //                    if (e.StartDateTime >= filterStartTime.Value && e.StartDateTime <= endOfDay)
            //                    {
            //                        filteredEvents.Add(e);
            //                    }
            //                }

            //                List<CalendarItem> filteredItems = _model.GetCalendarItems(filterStartTime.Value, filterEndTime.Value, false, 1);

            //                _viewHome.DisplayDataGrid(filteredEvents, _model.categories.List(), filteredItems);
            //            }
            //            else
            //            {
            //                List<Event> filteredEvents = new List<Event>();

            //                foreach (Event e in _model.events.List())
            //                {

            //                    if (e.StartDateTime >= filterStartTime.Value)
            //                    {
            //                        filteredEvents.Add(e);
            //                    }
            //                }

            //                List<CalendarItem> filteredItems = _model.GetCalendarItems(filterStartTime.Value, filterEndTime, false, 1);

            //                _viewHome.DisplayDataGrid(filteredEvents, _model.categories.List(), filteredItems);
            //            }
            //        }
            //        else
            //        {
            //            if (filterEndTime != null)
            //            {
            //                DateTime endOfDay = filterEndTime.Value.Date.AddDays(1).AddTicks(-1);
            //                List<Event> filteredEvents = new List<Event>();

            //                foreach (Event e in _model.events.List())
            //                {

            //                    if (e.StartDateTime <= endOfDay)
            //                    {
            //                        filteredEvents.Add(e);
            //                    }
            //                }

            //                List<CalendarItem> filteredItems = _model.GetCalendarItems(filterStartTime, filterEndTime.Value, false, 1);

            //                _viewHome.DisplayDataGrid(filteredEvents, _model.categories.List(), filteredItems);
            //            }
            //        }
            //    }

            //}
        }

        public void CancelFilterByCategory()
        {
            _viewHome.DisplayDataGrid(_model.events.List(), _model.categories.List(), _model.GetCalendarItems(null, null, false, 1));
        }
    }
}
