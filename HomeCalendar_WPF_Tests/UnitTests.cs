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
    }
}
