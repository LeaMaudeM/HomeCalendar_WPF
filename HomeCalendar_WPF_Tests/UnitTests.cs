using HomeCalendar_GUI;
using Calendar;
using System.Security.Policy;

namespace HomeCalendar_WPF_Tests
{
    public class TestView : BaseInterface, EventViewInterface, EventUpdateViewInterface, CategoryViewInterface, HomeViewInterface
    {
        public bool calledShowErrorMessage;
        public bool calledShowSuccessMessage;
        public bool calledLoadCategories;
        public bool calledLoadCategoryTypes;
        public bool calledDisplayDataGrid;
        public bool calledClearDataGrid;
        public bool calledRefreshDataGrid;
        public bool calledMonthDisplay;
        public bool calledCategoryDisplay;
        public bool calledMonthAndCateogryDisplay;
        public bool loadedInfo;


        public string message = "";

        public List<Event> receivedEvents = new List<Event>();
        public List<Category> receivedCategories = new List<Category>();
        public List<Category.CategoryType> receivedCategoryTypes = new List<Category.CategoryType>();
        public List<Dictionary<string, object>> recievedSummaryMonthCat = new List<Dictionary<string, object>>();
        public List<CalendarItemsByMonth> recievedMonthSummary = new List<CalendarItemsByMonth>();
        public List<CalendarItemsByCategory> recievedCategorySummary = new List<CalendarItemsByCategory>();

        public void DisplayErrorMessage(string message)
        {
            calledShowErrorMessage = true;
            this.message = message;
        }

        public void DisplaySuccessMessage(string message)
        {
            calledShowSuccessMessage = true;
            this.message = message;
        }

        public void LoadCategories(List<Category> categories)
        {
            calledLoadCategories = true;
            receivedCategories = categories;
        }

        public void LoadCategoryTypes(List<Category.CategoryType> categoryTypes)
        {
            calledLoadCategoryTypes = true;
            receivedCategoryTypes = categoryTypes;
        }

        public void DisplayDataGrid(List<Event> events, List<Category> categories, List<CalendarItem> calendarItems)
        {
            calledDisplayDataGrid = true;
            receivedEvents = events;
            receivedCategories = categories;
        }

        public void DisplayMonthSummary(List<CalendarItemsByMonth> monthSummary)
        {
            calledMonthDisplay = true;
            recievedMonthSummary = monthSummary;
        }

        public void DisplayCategorySummary(List<CalendarItemsByCategory> categorySummary)
        {
            calledCategoryDisplay = true;
            recievedCategorySummary = categorySummary;
        }

        public void DisplayCategoryAndMonthSummary(List<Dictionary<string, object>> monthAndCatSummary, List<Category> categories)
        {
            calledMonthAndCateogryDisplay = true;
            recievedSummaryMonthCat = monthAndCatSummary;
        }

        public void ClearDataGrid()
        {
            calledClearDataGrid = true;
            receivedEvents.Clear();
        }

        public void RefreshDataGrid()
        {
            calledRefreshDataGrid = true;
        }

        public void LoadInfo(DateTime dt, double time, string desc, Category cat)
        {
            loadedInfo = true;
        }
    }
    public class UnitTests
    {
        [Fact]
        public void TestConstructor()
        {
            TestView view = new TestView();

            Assert.False(view.calledLoadCategories);
            Assert.False(view.calledDisplayDataGrid);

            Presenter presenter = new Presenter(view, "test.db", false);

            Assert.NotNull(presenter);
            Assert.True(view.calledLoadCategories);
            Assert.True(view.calledDisplayDataGrid);
        }

        [Fact]
        public void TestAddEvent_ValidInputs_ShowsSuccess()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetEventView(view);

            view.calledShowSuccessMessage = false;
            Category testCat = new Category(1, "teest", Category.CategoryType.Event);
            string startTime = DateTime.Now.ToString("HH:mm");

            presenter.AddEvent(DateTime.Now, startTime, testCat, "30", "Work Meeting");

            Assert.True(view.calledShowSuccessMessage);
        }

        // Note: The Presenter does not validate the description, so it would still succeed even with an empty description.
        [Fact]
        public void TestAddEvent_EmptyDescription_DoesNotCrash()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetEventView(view);

            view.calledShowSuccessMessage = false;
            view.calledShowErrorMessage = false;
            string startTime = DateTime.Now.ToString("HH:mm");
            Category testCat = new Category(1, "teest", Category.CategoryType.Event);
            presenter.AddEvent(DateTime.Now, startTime, testCat, "30", "");

            Assert.True(view.calledShowSuccessMessage || view.calledShowErrorMessage);
        }

        [Fact]
        public void TestAddEvent_NegativeDuration_ShowsError()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetEventView(view);

            view.calledShowErrorMessage = false;
            Category testCat = new Category(1, "teest", Category.CategoryType.Event);
            string startTime = DateTime.Now.ToString("HH:mm");

            presenter.AddEvent(DateTime.Now, startTime, testCat, "-120", "Study");

            Assert.True(view.calledShowErrorMessage);
        }

        [Fact]
        public void TestAddEvent_DurationOfZero_ShowsSuccess()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetEventView(view);

            view.calledShowSuccessMessage = false;
            Category testCat = new Category(1, "teest", Category.CategoryType.Event);
            string startTime = DateTime.Now.ToString("HH:mm");
            presenter.AddEvent(DateTime.Now, startTime, testCat, "0", "Sleep");

            Assert.True(view.calledShowSuccessMessage);
        }

        [Fact]
        public void TestAddEvent_InvalidCategoryID_ShowsError()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetEventView(view);

            view.calledShowErrorMessage = false;
            Category testCat = new Category(-1, "teest", Category.CategoryType.Event);
            string startTime = DateTime.Now.ToString("HH:mm");

            presenter.AddEvent(DateTime.Now, startTime, testCat, "120", "Movie Night");

            Assert.True(view.calledShowErrorMessage);
        }

        [Fact]
        public void TestAddEvent_CategoryIDOfZero_ShowsError()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetEventView(view);

            view.calledShowErrorMessage = false;
            Category testCat = new Category(0, "teest", Category.CategoryType.Event);
            string startTime = DateTime.Now.ToString("HH:mm");

            presenter.AddEvent(DateTime.Now, startTime, testCat, "120", "Pizza dinner");

            Assert.True(view.calledShowErrorMessage);
        }

        [Fact]
        public void TestAddEvent_ModelThrows_ShowsError()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetEventView(view);

            view.calledShowErrorMessage = false;
            Category testCat = new Category(999, "teest", Category.CategoryType.Event);
            string startTime = DateTime.Now.ToString("HH:mm");

            presenter.AddEvent(DateTime.MinValue, startTime, testCat, "999", null);

            Assert.True(view.calledShowErrorMessage);
        }

        [Fact]
        public void TestAddEvent_InvalidTimeString_ShowsError()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetEventView(view);

            view.calledShowErrorMessage = false;
            Category testCat = new Category(-1, "teest", Category.CategoryType.Event);
            string startTime = "Bad time";

            presenter.AddEvent(DateTime.Now, startTime, testCat, "120", "Movie Night");

            Assert.True(view.calledShowErrorMessage);
        }

        [Fact]
        public void TestAddEvent_EmptyTimeString_ShowsError()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetEventView(view);

            view.calledShowErrorMessage = false;
            Category testCat = new Category(-1, "teest", Category.CategoryType.Event);
            string startTime = "";

            presenter.AddEvent(DateTime.Now, startTime, testCat, "120", "Movie Night");

            Assert.True(view.calledShowErrorMessage);
        }

        [Fact]
        public void TestAddEvent_InvalidHour_ShowsError()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetEventView(view);

            view.calledShowErrorMessage = false;
            Category testCat = new Category(-1, "teest", Category.CategoryType.Event);
            string startTime = "-1:1";

            presenter.AddEvent(DateTime.Now, startTime, testCat, "120", "Movie Night");

            Assert.True(view.calledShowErrorMessage);
        }

        [Fact]
        public void TestAddEvent_InvalidMinute_ShowsError()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetEventView(view);

            view.calledShowErrorMessage = false;
            Category testCat = new Category(-1, "teest", Category.CategoryType.Event);
            string startTime = "1:-1";

            presenter.AddEvent(DateTime.Now, startTime, testCat, "120", "Movie Night");

            Assert.True(view.calledShowErrorMessage);
        }

        [Fact]
        public void TestAddCategory_ValidInputs_ShowsSuccess()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);

            presenter.SetCategoryView(view);

            view.calledShowSuccessMessage = false;

            presenter.AddCategory("Friends", Category.CategoryType.Event);

            Assert.True(view.calledShowSuccessMessage);
        }

        [Fact]
        public void TestAddCategory_ValidInputs_CallsLoadCategories()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);

            presenter.SetCategoryView(view);
            presenter.SetEventView(view);

            view.calledLoadCategories = false;

            presenter.AddCategory("Festival", Category.CategoryType.AllDayEvent);

            Assert.True(view.calledLoadCategories);
        }

        [Fact]
        public void TestAddCategory_ValidInputs_DoesNotShowError()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);

            presenter.SetCategoryView(view);
            presenter.SetEventView(view);

            view.calledShowErrorMessage = false;

            presenter.AddCategory("Festival", Category.CategoryType.AllDayEvent);

            Assert.False(view.calledShowErrorMessage);
        }

        [Fact]
        public void TestAddCategory_EmptyDescription_ShowsError()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetCategoryView(view);

            view.calledShowErrorMessage = false;

            presenter.AddCategory("", Category.CategoryType.Event);

            Assert.True(view.calledShowErrorMessage);
        }

        [Fact]
        public void TestAddCategory_EmptyDescription_DoesNotShowSuccess()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetCategoryView(view);

            view.calledShowSuccessMessage = false;

            presenter.AddCategory("", Category.CategoryType.Event);

            Assert.False(view.calledShowSuccessMessage);
        }

        [Fact]
        public void TestAddCategory_NullDescription_ShowsError()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetCategoryView(view);

            view.calledShowErrorMessage = false;

            presenter.AddCategory(null, Category.CategoryType.Event);

            Assert.True(view.calledShowErrorMessage);
        }

        [Fact]
        public void TestAddCategory_NullDescription_DoesNotShowSuccess()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetCategoryView(view);

            view.calledShowSuccessMessage = false;

            presenter.AddCategory(null, Category.CategoryType.Event);

            Assert.False(view.calledShowSuccessMessage);
        }

        [Fact]
        public void TestAddCategory_EmptyDescription_DoesNotLoadCategories()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetCategoryView(view);

            view.calledLoadCategories = false;

            presenter.AddCategory("", Category.CategoryType.Event);

            Assert.False(view.calledLoadCategories);
        }

        [Fact]
        public void TestAddCategory_NullDescription_DoesNotLoadCategories()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetCategoryView(view);

            view.calledLoadCategories = false;

            presenter.AddCategory(null, Category.CategoryType.Event);

            Assert.False(view.calledLoadCategories);
        }

        [Fact]
        public void TestAddCategory_CategoryHasBeenAdded()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetCategoryView(view);
            presenter.SetEventView(view);

            view.calledLoadCategories = false;

            presenter.AddCategory("School", Category.CategoryType.Event);

            Assert.True(view.receivedCategories.Count > 0);
        }

        [Fact]
        public void TestAddCategory_CategoryExistsInList()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetCategoryView(view);
            presenter.SetEventView(view);

            view.calledLoadCategories = false;

            presenter.AddCategory("Read", Category.CategoryType.Event);

            bool exists = false;

            foreach(Category category in view.receivedCategories)
            {
                if (category.Description == "Read")
                {
                    exists = true;
                    break;
                }
            }

            Assert.True(exists);
        }

        [Fact]
        public void TestAddCategory_CategoryTypeIsValid()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetCategoryView(view);
            presenter.SetEventView(view);

            view.calledLoadCategories = false;

            presenter.AddCategory("Leisure", Category.CategoryType.AllDayEvent);

            Category? category = null;

            foreach (Category c in view.receivedCategories)
            {
                if (c.Description == "Leisure")
                {
                    category = c;
                    break;
                }
            }

            Assert.NotNull(category);
            Assert.Equal(Category.CategoryType.AllDayEvent, category.Type);
        }

        [Fact]
        public void TestFilterAndSummarize_SummaryByCategory_Success()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);
            presenter.SetEventView(view);

            presenter.AddCategory("Personal", Category.CategoryType.Event);
            Category personalCat = view.receivedCategories.First(c => c.Description == "Personal");
            presenter.AddEvent(new DateTime(2026, 5, 10), "10:00", personalCat, "60", "Event 1");

            view.calledCategoryDisplay = false;

            presenter.FilterAndSummarize(null, null, null, true, false);
            Assert.True(view.calledCategoryDisplay);
            Assert.NotNull(view.recievedCategorySummary);
        }

        [Fact]
        public void TestFilterAndSummarize_SummaryByCategorySuccess_WithFilteredDateRange()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);
            presenter.SetEventView(view);

            presenter.AddCategory("Work", Category.CategoryType.Event);
            Category workCat = view.receivedCategories.First(c => c.Description == "Work");
            presenter.AddEvent(new DateTime(2026, 5, 15), "14:00", workCat, "120", "Event 2");

            view.calledCategoryDisplay = false;

            presenter.FilterAndSummarize(new DateTime(2026, 5, 1), new DateTime(2026, 5, 31), null, true, false);

            Assert.True(view.calledCategoryDisplay);
            Assert.NotNull(view.recievedCategorySummary);
        }

        [Fact]
        public void TestFilterAndSummarize_SummaryByMonth_Success()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);
            presenter.SetEventView(view);

            presenter.AddCategory("Personal", Category.CategoryType.Event);
            Category personalCat = view.receivedCategories.First(c => c.Description == "Personal");
            presenter.AddEvent(new DateTime(2026, 3, 10), "10:00", personalCat, "30", "March Event");

            view.calledMonthDisplay = false;

            presenter.FilterAndSummarize(null, null, null, false, true);


            Assert.True(view.calledMonthDisplay);
            Assert.NotNull(view.recievedMonthSummary);
        }

        [Fact]
        public void TestFilterAndSummarize_SummaryByMonthSuccess_WithFilteredDateRange()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);
            presenter.SetEventView(view);

            presenter.AddCategory("Personal", Category.CategoryType.Event);
            Category personalCat = view.receivedCategories.First(c => c.Description == "Personal");

            presenter.AddEvent(new DateTime(2026, 4, 15), "12:00", personalCat, "45", "April Event");
            presenter.AddEvent(new DateTime(2026, 6, 01), "12:00", personalCat, "45", "June Event");

            view.calledMonthDisplay = false;

            DateTime start = new DateTime(2026, 4, 1);
            DateTime end = new DateTime(2026, 4, 30);

            presenter.FilterAndSummarize(start, end, null, false, true);

            Assert.True(view.calledMonthDisplay);
            Assert.Single(view.recievedMonthSummary);
        }

        [Fact]
        public void TestFilterAndSummarize_SummaryByMonthAndCategory_Success()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);
            presenter.SetEventView(view);

            presenter.AddCategory("Family", Category.CategoryType.Event);
            Category familyCat = view.receivedCategories.First(c => c.Description == "Family");
            presenter.AddEvent(new DateTime(2026, 3, 4), "12:00", familyCat, "90", "Hospital Visit");

            view.calledMonthAndCateogryDisplay = false;

            presenter.FilterAndSummarize(null, null, null, true, true);

            Assert.True(view.calledMonthAndCateogryDisplay);
            Assert.NotNull(view.recievedSummaryMonthCat);
        }

        [Fact]
        public void TestFilterAndSummarize_SummaryByMonthAndCategorySuccess_WithFilteredDateRange()
        {

            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);
            presenter.SetEventView(view);

            presenter.AddCategory("Family", Category.CategoryType.Event);
            Category familyCat = view.receivedCategories.First(c => c.Description == "Family");
            presenter.AddEvent(new DateTime(2026, 3, 4), "12:00", familyCat, "90", "Hospital Visit");

            view.calledMonthAndCateogryDisplay = false;

            DateTime start = new DateTime(2026, 3, 1);
            DateTime end = new DateTime(2026, 3, 31);

            presenter.FilterAndSummarize(start, end, null, true, true);

            Assert.True(view.calledMonthAndCateogryDisplay);
            Assert.NotNull(view.recievedSummaryMonthCat);
        }

        [Fact]
        public void TestFilterByDate_ValidDateRange_ReturnsOnlyEventsWithinRange()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);

            presenter.SetEventView(view);

            Category category = new Category(1, "School", Category.CategoryType.Event);

            // Inside of given range.
            presenter.AddEvent(new DateTime(2026, 1, 10), "10:00", category, "60", "English");

            // Outside of given range.
            presenter.AddEvent(new DateTime(2026, 6, 10), "10:00", category, "60", "Math");

            view.calledDisplayDataGrid = false;

            presenter.FilterAndSummarize(new DateTime(2026, 6, 1), new DateTime(2026, 6, 30), null, false, false);

            Assert.True(view.calledDisplayDataGrid);
            Assert.Single(view.receivedEvents);
            Assert.Equal("Math", view.receivedEvents[0].Details);
        }

        [Fact]
        public void TestFilterByDate_StartDateAfterEndDate_ReturnsNoEvent()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);

            presenter.SetEventView(view);

            Category category = new Category(2, "Family", Category.CategoryType.Event);

            presenter.AddEvent(new DateTime(2025, 3, 15), "03:00", category, "120", "Grandma's visit");

            view.calledDisplayDataGrid = false;

            presenter.FilterAndSummarize(new DateTime(2026, 3, 31), new DateTime(2026, 3, 1), null, false, false);

            Assert.True(view.calledDisplayDataGrid);
            Assert.Empty(view.receivedEvents);
        }

        [Fact]
        public void TestFilterByDate_StartDateSameAsEndDate_ReturnsOnlyEventsOnThatDay()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);

            presenter.SetEventView(view);

            Category category1 = new Category(2, "Family", Category.CategoryType.Event);
            Category category2 = new Category(3, "Friends", Category.CategoryType.Event);

            presenter.AddEvent(new DateTime(2026, 8, 23), "09:00", category2, "360", "Amelia's Birthday Party");
            presenter.AddEvent(new DateTime(2026, 8, 23), "02:00", category1, "360", "Sister's pizza date at the park");
            presenter.AddEvent(new DateTime(2026, 12, 31), "11:59", category2, "10", "New Year's Countdown");

            view.calledDisplayDataGrid = false;

            presenter.FilterAndSummarize(new DateTime(2026, 8, 23), new DateTime(2026, 8, 23), null, false, false);

            Assert.True(view.calledDisplayDataGrid);
            Assert.Equal(2, view.receivedEvents.Count);
            Assert.Equal("Amelia's Birthday Party", view.receivedEvents[0].Details);
            Assert.Equal("Sister's pizza date at the park", view.receivedEvents[1].Details);
        }

        [Fact]
        public void TestFilterByCategory_ValidCategory_FiltersCorrectly()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);

            presenter.SetEventView(view);

            presenter.AddCategory("Personal", Category.CategoryType.Event);
            presenter.AddCategory("Stargazing", Category.CategoryType.Event);

            Category personalCategory = view.receivedCategories.First(c => c.Description == "Personal");
            Category stargazingCategory = view.receivedCategories.First(c => c.Description == "Stargazing");

            presenter.AddEvent(new DateTime(2026, 5, 30), "10:00", personalCategory, "120", "Solo Movie Night");
            presenter.AddEvent(new DateTime(2026, 7, 3), "09:00", stargazingCategory, "60", "Stargazing by the pool");

            view.calledDisplayDataGrid = false;

            presenter.FilterAndSummarize(null, null, personalCategory, false,false);

            Assert.True(view.calledDisplayDataGrid);
            Assert.Single(view.receivedEvents);
            Assert.Equal("Solo Movie Night", view.receivedEvents[0].Details);
            Assert.Equal(personalCategory.Id, view.receivedEvents[0].Category);
        }

        [Fact]
        public void TestCancelFilterByCategory_DisplayAllEvents()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);

            presenter.SetEventView(view);

            presenter.AddCategory("Personal", Category.CategoryType.Event);
            presenter.AddCategory("Stargazing", Category.CategoryType.Event);

            Category personalCategory = view.receivedCategories.First(c => c.Description == "Personal");
            Category stargazingCategory = view.receivedCategories.First(c => c.Description == "Stargazing");

            presenter.AddEvent(new DateTime(2026, 5, 30), "10:00", personalCategory, "120", "Solo Movie Night");
            presenter.AddEvent(new DateTime(2026, 7, 3), "09:00", stargazingCategory, "60", "Stargazing by the pool");

            view.calledDisplayDataGrid = false;

            presenter.FilterAndSummarize(null, null, personalCategory, false, false);

            // Filter.
            Assert.Single(view.receivedEvents);

            presenter.CancelFilterByCategory();

            // Make sure the filter doesn't apply anymore.
            Assert.True(view.calledDisplayDataGrid);
            Assert.Equal(2, view.receivedEvents.Count);
        }

        [Fact]
        public void TestUpdateEvent_ValidInputs_ShowsSuccess()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);

            presenter.SetEventView(view);

            Category category = new Category(2, "Family", Category.CategoryType.Event);

            presenter.AddEvent(new DateTime(2026, 3, 4), "12:00", category, "90", "Hospital Visit");

            view.calledDisplayDataGrid = false;

            presenter.UpdateEvent(new DateTime(2026, 4, 4), "01:00", category, "90", "Grandma's Recovery Ceremony");

            Assert.True(view.calledRefreshDataGrid);
            Assert.True(view.calledShowSuccessMessage);
        }

        [Fact]
        public void TestUpdateEvent_InvalidTime_ShowsError()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);

            presenter.SetEventView(view);

            Category category = new Category(2, "Family", Category.CategoryType.Event);

            presenter.AddEvent(new DateTime(2026, 3, 4), "12:00", category, "90", "Hospital Visit");

            view.calledDisplayDataGrid = false;

            presenter.UpdateEvent(new DateTime(2026, 4, 4), "56:00", category, "90", "Grandma's Recovery Ceremony");

            Assert.True(view.calledShowErrorMessage);
            Assert.False(view.calledDisplayDataGrid);
        }

        [Fact]
        public void TestUpdateEvent_NegativeDuration_ShowsError()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);

            presenter.SetEventView(view);

            Category category = new Category(2, "Family", Category.CategoryType.Event);

            presenter.AddEvent(new DateTime(2026, 3, 4), "12:00", category, "90", "Hospital Visit");

            view.calledDisplayDataGrid = false;

            presenter.UpdateEvent(new DateTime(2026, 4, 4), "12:00", category, "-90", "Grandma's Recovery Ceremony");

            Assert.True(view.calledShowErrorMessage);
            Assert.False(view.calledDisplayDataGrid);
        }

        [Fact]
        public void TestUpdateEvent_NullDate_ShowsError()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);

            presenter.SetEventView(view);

            Category category = new Category(2, "Family", Category.CategoryType.Event);

            presenter.AddEvent(new DateTime(2026, 3, 4), "12:00", category, "90", "Hospital Visit");

            view.calledDisplayDataGrid = false;

            presenter.UpdateEvent(null, "12:00", category, "-90", "Grandma's Recovery Ceremony");

            Assert.True(view.calledShowErrorMessage);
            Assert.False(view.calledDisplayDataGrid);
        }

        [Fact]
        public void TestUpdateEvent_CallsRefreshDataGrid_AfterSuccess()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);

            presenter.SetEventView(view);

            Category category = new Category(2, "Family", Category.CategoryType.Event);

            presenter.AddEvent(new DateTime(2026, 3, 4), "12:00", category, "90", "Hospital Visit");

            view.calledDisplayDataGrid = false;

            presenter.UpdateEvent(new DateTime(2026, 4, 4), "01:00", category, "90", "Grandma's Recovery Ceremony");

            Assert.True(view.calledShowSuccessMessage);
            Assert.True(view.calledRefreshDataGrid);
        }

        [Fact]
        public void TestDeleteEvent_CallsRefreshDataGrid_AfterSuccess()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);

            presenter.SetEventView(view);

            Category category = new Category(2, "Family", Category.CategoryType.Event);

            presenter.AddEvent(new DateTime(2026, 3, 4), "12:00", category, "90", "Hospital Visit");
            presenter.SetEventUpdateView(view, 1);

            presenter.LoadEventInfo(1);

            view.calledRefreshDataGrid = false;
            view.calledShowSuccessMessage = false;

            presenter.DeleteEvent();

            Assert.True(view.calledRefreshDataGrid);
            Assert.True(view.calledShowSuccessMessage);
            Assert.True(view.loadedInfo);
        }

        [Fact]
        public void TestChangesMadeOnEvent_SomethingChanged_ReturnsTrue()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);

            presenter.SetEventView(view);

            Category category = new Category(2, "Family", Category.CategoryType.Event);

            presenter.AddEvent(new DateTime(2026, 3, 4), "12:00", category, "90", "Hospital Visit");

            presenter.SetEventUpdateView((EventUpdateViewInterface)view, 1);

            bool result = presenter.ChangesMadeOnEvent(new DateTime(2026, 3, 4), 60, "Hospital Visit", category);

            Assert.True(result);
        }

        [Fact]
        public void TestChangesMadeOnEvent_NothingChanged_ReturnsFalse()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);

            presenter.SetEventView(view);

            Category category = new Category(2, "Family", Category.CategoryType.Event);

            presenter.AddEvent(new DateTime(2026, 3, 4), "12:00", category, "90", "Hospital Visit");

            presenter.SetEventUpdateView((EventUpdateViewInterface)view, 1);

            bool result = presenter.ChangesMadeOnEvent(new DateTime(2026, 3, 4) + TimeSpan.Parse("12:00"), 90, "Hospital Visit", category);

            Assert.False(result);
        }

        [Fact]
        public void TestLoadCategories_CallsViewLoadCategories()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", true);

            view.calledLoadCategories = false;

            presenter.LoadCategories(view);

            Assert.True(view.calledLoadCategories);
        }
    }
}