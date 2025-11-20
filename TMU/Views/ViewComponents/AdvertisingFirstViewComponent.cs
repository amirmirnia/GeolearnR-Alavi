using Core.TMU.Service.ITMUService;
using Data.TMU.Model.baner;
using Microsoft.AspNetCore.Mvc;

namespace TMU.Views.ViewComponents
{
    public class AdvertisingFirstViewComponent : ViewComponent
    {
        private IGeneric<baner> _gbaner;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public AdvertisingFirstViewComponent(IGeneric<baner> gbaner, IHttpContextAccessor httpContextAccessor)
        {
            _gbaner = gbaner;
            _httpContextAccessor = httpContextAccessor;
        }
      
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var cookieOptions = new CookieOptions
            {
                Expires = DateTime.Now.AddMinutes(30),
                Path = "/",
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax
            };

            _httpContextAccessor.HttpContext.Response.Cookies.Append("AdvertisingFirst", "AdvertisingFirst", cookieOptions);

            var first = _gbaner.GetEntity(p => p.typebaner == "first");
            return await Task.FromResult((IViewComponentResult)View("AdvertisingFirst", first));
        }
    }
}
