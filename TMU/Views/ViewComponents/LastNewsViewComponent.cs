using Core.TMU.Service.ITMUService;
using Microsoft.AspNetCore.Mvc;

namespace TMU.Views.ViewComponents
{
    public class LastNewsViewComponent : ViewComponent
    {
        private INews _news;
        public LastNewsViewComponent(INews news)
        {
            _news = news;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {

            var model = _news.GetAllNews(1, null, null, 4, false);
            return await Task.FromResult((IViewComponentResult)View("LastNews", model));
        }
    }
}
