using Core.TMU.Service.ITMUService;
using Microsoft.AspNetCore.Mvc;

namespace TMU.Views.ViewComponents
{
    public class LastCourseViewComponent: ViewComponent
    {
        private ICourse _Course;
        public  LastCourseViewComponent( ICourse Course)
        {
            _Course = Course;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {

            var model = _Course.GetAllCourse(1, null, null,5, null);
            return await Task.FromResult((IViewComponentResult)View("LastCourse", model));
        }
    }
}
