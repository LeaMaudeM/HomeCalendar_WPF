using Calendar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeCalendar_GUI
{
    public interface CategoryViewInterface : BaseInterface
    {
        void LoadCategoryTypes(List<Category.CategoryType> types);
    }
}
