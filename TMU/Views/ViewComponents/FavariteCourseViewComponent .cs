using Core.TMU.Service.ITMUService;
using Microsoft.AspNetCore.Mvc;

namespace TMU.Views.ViewComponents
{
    public class FavariteCourseViewComponent : ViewComponent
    {
        private ICourse _Course;
        public FavariteCourseViewComponent(ICourse Course)
        {
            _Course = Course;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {

            var model = _Course.GetAllCourse(1, null, null, 8, null);
            return await Task.FromResult((IViewComponentResult)View("FavariteCourse", model));
        }
    }
}
