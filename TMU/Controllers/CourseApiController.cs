using Core.TMU.Service.ITMUService;
using Data.TMU.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace TMU.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseApiController : ControllerBase
    {
        private ContextTMU _Db;
        public CourseApiController(ContextTMU Db)
        {
            _Db = Db;
        }

        [Produces("application/json")]
        [HttpGet("Search")]
        public async Task<IActionResult> Search()
        {
            var term = HttpContext.Request.Query["term"].ToString();

            var resualt = _Db.Courses
                .Where(p => p.Tag.Contains(term))
                .Select(p => p.name)
                .ToList();
            //var resualtDescriptioncourse = _Db.Courses
            //    .Where(p => p.Description.Contains(term))
            //    .Select(p => p.name)
            //    .ToList();

            //var combinedList = resualt.Concat(resualtDescriptioncourse).ToList();

            var resualtnews = _Db.News
               .Where(p => p.Tags.Contains(term))
               .Select(p => p.TitelNews)
               .Select(p => "مقاله " + p).ToList()
            .ToList();

            //var resualtDescriptionnews = _Db.News
            //   .Where(p => p.DescriptionNews.Contains(term))
            //   .Select(p => p.TitelNews)
            //   .Select(p => "مقاله " + p).ToList()
            //.ToList();


            var combinedList = resualt.Concat(resualtnews).ToList();
            //var combinedListdescription = resualtDescriptioncourse.Concat(resualtDescriptionnews).ToList();
            //var combine = combinedList.Concat(combinedListdescription).ToList();

            ////منحصر به فرد کردن
            //Dictionary<string, string> uniqueValuesDict = new Dictionary<string, string>();

            //foreach (var value in resualtDescriptioncourse)
            //{
            //    // اگر کلید در دیکشنری نبود، آن را اضافه کنید
            //    if (!uniqueValuesDict.ContainsKey(value))
            //    {
            //        uniqueValuesDict.Add(value, value);
            //    }
            //}

            //// حالا می‌توانید مقادیر منحصر به فرد را از دیکشنری استخراج کنید
            //List<string> uniqueValues = uniqueValuesDict.Values.ToList();

            return Ok(combinedList);
        }
    }
}
