using HomeCalendar_GUI;
using Calendar;

namespace HomeCalendar_WPF_Tests
{
    public class TestView : HomeViewInterface, EventViewInterface, CategoryViewInterface
    {
        public bool calledShowErrorMessage;
        public bool calledShowSuccessMessage;
        public bool calledLoadCategories;
        public bool calledLoadCategoryTypes;

        public string message = "";

        public List<Category> receivedCategories = new List<Category>();
        public List<Category.CategoryType> receivedCategoryTypes = new List<Category.CategoryType>();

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
    }
    public class UnitTests
    {
        [Fact]
        public void TestConstructor()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetCategoryView(view);

            view.calledShowSuccessMessage = false;

            presenter.AddCategory("School", Category.CategoryType.AllDayEvent);

            Assert.IsType<Presenter>(presenter);
            Assert.True(view.calledShowSuccessMessage);
        }

        [Fact]
        public void TestConstructor_NullView_BreaksOnUse()
        {
            TestView? view = null;
            Presenter presenter = new Presenter(view, "test.db", false);

            Assert.Throws<NullReferenceException>(() => presenter.AddCategory("Test", Category.CategoryType.Event));
        }

        [Fact]
        public void TestConstructor_EmptyPath_DoesNotCrash()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "", false);

            presenter.SetCategoryView(view);

            view.calledShowSuccessMessage = false;

            presenter.AddCategory("Gym", Category.CategoryType.Event);

            Assert.IsType<Presenter>(presenter);
            Assert.True(view.calledShowSuccessMessage);
        }

        [Fact]
        public void TestConstructor_NullPath_DoesNotCrash()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, null, false);

            presenter.SetCategoryView(view);

            view.calledShowSuccessMessage = false;

            presenter.AddCategory("Work", Category.CategoryType.AllDayEvent);

            Assert.IsType<Presenter>(presenter);
            Assert.True(view.calledShowSuccessMessage);
        }

        [Fact]
        public void TestAddCategory_ValidInputs_ShowsSuccess()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetCategoryView(view);

            view.calledShowSuccessMessage = false;

            presenter.AddCategory("Friends", Category.CategoryType.Event);

            Assert.True(view.calledShowSuccessMessage);
        }

        [Fact]
        public void TestAddCategory_ValidInputs_CallsLoadCategories()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

            presenter.SetCategoryView(view);
            presenter.SetEventView(view);

            view.calledLoadCategories = false;

            presenter.AddCategory("Festival", Category.CategoryType.AllDayEvent);

            Assert.True(view.calledLoadCategories);
        }

        [Fact]
        public void TestAddCategory_ValidInputs_DoesNotShowsError()
        {
            TestView view = new TestView();
            Presenter presenter = new Presenter(view, "test.db", false);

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
        public void TestAddCategory_EmptyDescription_DoesNotShowsSuccess()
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
        public void TestAddCategory_NullDescription_DoesNotShowsSuccess()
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
    }
}
