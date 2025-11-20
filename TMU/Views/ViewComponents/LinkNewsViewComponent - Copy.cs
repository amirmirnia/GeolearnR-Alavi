using Core.TMU.Service.ITMUService;
using Microsoft.AspNetCore.Mvc;

namespace TMU.Views.ViewComponents
{
    public class LinkNewsViewComponent : ViewComponent
    {
        private INews _news;
        public LinkNewsViewComponent(INews news)
        {
            _news = news;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {

            var model = _news.GetAllNews(1, null, null, 8,false, null);
            return await Task.FromResult((IViewComponentResult)View("LinkNews", model));
        }
    }
}
