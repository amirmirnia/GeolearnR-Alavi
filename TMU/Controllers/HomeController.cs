using Core.TMU.Convertor;
using Core.TMU.Genarator;
using Core.TMU.Security;
using Core.TMU.Sender;
using Core.TMU.Service.ITMUService;
using Data.TMU.Model;
using Data.TMU.Model.baner;
using Data.TMU.Model.Course;
using Data.TMU.Model.EmailNews;
using Data.TMU.Model.FileDownload;
using Data.TMU.Model.News;
using Data.TMU.Model.Page;
using Data.TMU.Model.sitemap;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Globalization;
using System.Text.Json;
using TMU.Component.Share;
using static System.Net.Mime.MediaTypeNames;

namespace TMU.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class HomeController : Controller
    {
        private IUser _User;
        private INews _news;
        private ICourse _Course;
        private IFDownload _IFileDownload;
        private IGeneric<Course> _gCourse;
        private IGeneric<FileDownload> _gFileDownload;
        private IGeneric<FileCourse> _gFileCourse;
        private IGeneric<CourseComment> _gCourseComment;
        private IGeneric<NewsComment> _gNewsComment;
        private ISlider _Slider;
        private IGeneric<baner> _gbaner;
        private IGeneric<News> _gNews;
        private IGeneric<User> _guser;
        private Imenu _Menu;
        private IGeneric<Data.TMU.Model.Page.Page> _gPage;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private IViewRenderService _renderService;

        public HomeController(IHttpContextAccessor httpContextAccessor, IGeneric<FileDownload> gFileDownload, IGeneric<baner> gbaner, IFDownload IFileDownload, IGeneric<User> guser, IUser User, ISlider Slider, IGeneric<NewsComment> gNewsComment, IGeneric<FileCourse> gFileCourse, INews news, IGeneric<CourseComment> gCourseComment, ICourse Course, IGeneric<Course> gCourse, IViewRenderService renderService, IGeneric<News> gNews, Imenu Menu, IGeneric<Data.TMU.Model.Page.Page> gPage)
        {
            _httpContextAccessor = httpContextAccessor;
            _gFileCourse = gFileCourse;
            _news = news;
            _gbaner = gbaner;
            _IFileDownload = IFileDownload;
            _gFileDownload = gFileDownload;
            _gNewsComment = gNewsComment;
            _guser = guser;
            _Course = Course;
            _gCourse = gCourse;
            _gCourseComment = gCourseComment;
            _User = User;
            _gNews = gNews;
            _renderService = renderService;

            _Menu = Menu;
            _gPage = gPage;
            _Slider = Slider;

        }
       
        public IActionResult Error(int? statusCode = null)
        {
            ViewBag.link = "Error/" + ShortLink.Make(6);
            ViewBag.Code = "404";
            if (statusCode.HasValue)
            {
                if (statusCode.Value == 404 || statusCode.Value == 500)
                {
                    ViewBag.Code = statusCode.ToString();
                    return View();
                }
            }
            return View();
        }

        [Route("contact-us")]
        public IActionResult contactus()
        {

            ViewBag.ShowAlert = "";
            return View();
        }

        [Route("contact-us")]
        [HttpPost]
        public IActionResult contactus(UserCountactUsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ShowAlert = "";
                return View(model);
            }
            var Body = _renderService.RenderToStringAsync("_contact-UsEmail", model);
            SendEmail.Send("geolearnr@gmail.com", model.Titel, Body);
            ModelState.Clear();
            TempData["Notification"] = "پیام شما با موفقیت ارسال شد";
            return RedirectToAction("Index");
        }
        [ActionName("Index")]
        public IActionResult Index()
        {
            

            var Notification = TempData["Notification"] as string;
            if (Notification == null)
            {
                ViewBag.Notification = "";
            }
            else
            {
                ViewBag.Notification = Notification;

            }
            ViewBag.slider = _Slider.GetAllSlider(1, null, 10, true);
            //ViewBag.News = _news.GetAllNews(1, null, null, 4, false);
            //ViewBag.course = _Course.GetAllCourse(1, null, null, 8, null);
            //ViewBag.Bestcourse = _Course.GetAllCourse(1, null, null, 8, null,null,true);
            //ViewBag.BestNews=_news.GetAllNews(1, null, null, 4, false,null,true);

            return View();
        }

        [Route("AddEmailSendNews")]
        public async Task<IActionResult> AddEmailSendNews(string EmailNews)
        {
            if (EmailNews != null && Email.IsValidEmail(EmailNews) && !await _news.IsExistEmailSendNews(EmailNews))
            {
                await _news.AddEmailSendNews(EmailNews);
                return Json(new { success = true, message = "ممنون از ثبت نام در خبرنامه" });
            }
            return Json(new { success = false,message="لطفا ایمیل را وارد نمایید"});
        }

        #region course

        public void ViewCourse(int id)
        {
            try
            {
                var Course = _gCourse.GetById(id);
                var countviewCourse = Course.view;
                if (!Request.Cookies.TryGetValue($"postcourse_{id}", out _))
                {
                    //countviewCourse = Course.view--;
                    //_gCourse.Update(Course);
                    //Response.Cookies.Delete($"postcourse_{id}");

                    Response.Cookies.Append($"postcourse_{id}", "ViewCourse", new CookieOptions { Expires = DateTime.Now.AddDays(30) });
                    countviewCourse = Course.view++;
                    _gCourse.Update(Course);

                }
            }
            catch (Exception)
            {

                 StatusCode(404);
            }

        }

        [Route("Course/DownloadCode/{idFile}")]
        public IActionResult DownloadCode(int idFile)
        {
            try
            {
                var file = _gFileCourse.GetById(idFile);
                var path = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\video\FileCode",
                    file.fileCode);
                if (!file.Lock)
                {
                    var filebyte = System.IO.File.ReadAllBytes(path);
                    return File(filebyte, "application/force-download", file.fileCode);
                }
                if (User.Identity.IsAuthenticated)
                {
                    if (file.Lock == true || _Course.IsBuyCurseuser(User.Identity.Name, file.IdC))
                    {
                        var filebyte = System.IO.File.ReadAllBytes(path);
                        return File(filebyte, "application/force-download", file.fileCode);
                    }
                }
                return NotFound();
            }
            catch (Exception)
            {

                return NotFound();
            }
        }


        [Route("Course/Download/{idFile}")]
        public IActionResult Download(int idFile)
        {
            try
            {
                var file = _gFileCourse.GetById(idFile);
                var path = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\video\Course",
                    file.file);
                if (!file.Lock)
                {
                    var filebyte = System.IO.File.ReadAllBytes(path);
                    return File(filebyte, "application/force-download", file.file);
                }
                if (User.Identity.IsAuthenticated)
                {
                    if (file.Lock == true || _Course.IsBuyCurseuser(User.Identity.Name, file.IdC))
                    {
                        var filebyte = System.IO.File.ReadAllBytes(path);
                        return File(filebyte, "application/force-download", file.file);
                    }
                }
                return NotFound();
            }
            catch (Exception)
            {

                return NotFound();
            }
        }
        [Route("C/{id}")]
        public IActionResult ShowShortCourse(string id)
        {
            var course = _gCourse.GetEntity(p => p.ShortKey == id);

            if (course != null)
            {
                Uri uri = new Uri("http://geolearnr.ir/Course/" + +course.Id);

                //Uri uri = new Uri("https://localhost:5001/Course/" + course.Id);

                var s = uri.AbsoluteUri;               
                return Redirect(uri.AbsoluteUri);
            }
            return StatusCode(404);
        }

        [Route("Course/{id}/{name?}")]
        public IActionResult Course(int id, int filecourse)
        {
            ViewBag.videocourse = _Course.GetAllVideoCourse(1, null, 100, id);
            var course = _gCourse.GetById(id);
            if (course == null)
            {
                return Redirect("/");
            }
            ViewCourse(course.Id);
            _gCourse.Update(course);
            if (filecourse != 0)
            {
                if (User.Identity.IsAuthenticated)
                {
                    if (!course.Lock)
                    {
                        ViewBag.filecourse = _gFileCourse.GetById(filecourse);
                    }
                    else
                    {
                        if (_Course.IsBuyCurseuser(User.Identity.Name, id))
                        {
                            ViewBag.filecourse = _gFileCourse.GetById(filecourse);
                        }
                    }

                }
            }
            return View(course);
        }



        [Route("AllCourse")]
        public IActionResult AllCourse(int idpage = 1, string titel = null, string tag = null, string monycourse = null, string term = null, string author = null)
        {
            ViewBag.titel = titel;
            ViewBag.tag = tag;
            if (author != null)
            {
                ViewBag.author = author;
            }
            else
            {
                ViewBag.author = null;
            }
            if (tag == null)
            {
                tag = term;
            }
            ViewBag.monycourse = monycourse;
            ViewBag.course = _Course.GetAllCourse(idpage, term, tag, 12, author, monycourse);

            return View();
        }
        [Route("addcomment")]
        [HttpPost]
        public IActionResult addcomment(string userid = null, string courseid = null, string CMText = "")
        {
            CMText = CMText.SA();
            CourseComment CM = new CourseComment
            {
                comment = CMText,
                IsAllow = false,
                idAuthor = _gCourse.GetById(int.Parse(courseid)).author,
                Date = DateTime.Now,
                idC = int.Parse(courseid),
                idU = int.Parse(userid)

            };

            _gCourseComment.Insert(CM);
            return View("showcomment", _Course.GetAllCourseComment(CM.idC, 1));
        }
        [Route("showcomment/{courseid}/{pageid?}")]
        public IActionResult showcomment(int courseid, int pageid = 1)
        {
            return View(_Course.GetAllCourseComment(courseid, pageid));
        }
        #endregion

        #region sitemap

        [HttpGet("sitemap.xml")]
        public async Task<IActionResult> sitemap()
        {
            ViewBag.HttpContext = _httpContextAccessor.HttpContext;
            return View();
        }

        [HttpGet("sitemap-course.xml")]
        public async Task<IActionResult> sitemapcourse()
        {
            var urls = new List<SitemapUrl>();
            var Course = await _gCourse.GetAllasync();

            foreach (var c in Course)
            {
                urls.Add(new SitemapUrl
                {
                    Loc = "http://geolearnr.ir/C/" + c.ShortKey,
                    LastModified = c.Date,
                    ChangeFrequency = "daily",
                    Priority = 0.8f
                });
            }
            ViewBag.HttpContext = _httpContextAccessor.HttpContext;
            return View(urls);
        }

        [HttpGet("sitemap-News.xml")]
        public async Task<IActionResult> sitemapNews()
        {
            var urls = new List<SitemapUrl>();
            var news = await _gNews.GetAllasync();

            foreach (var n in news)
            {
                urls.Add(new SitemapUrl
                {
                    Loc = "http://geolearnr.ir/C/" + n.ShortKey,
                    LastModified = n.DetaNews,
                    ChangeFrequency = "daily",
                    Priority = 0.8f
                });
            }
            ViewBag.HttpContext = _httpContextAccessor.HttpContext;
            return View(urls);
        }
        #endregion


        #region news
        public void Viewnews(int id)
        {
            try
            {

                var news = _gNews.GetById(id);
                var countviewnews = news.CountView;
                if (!Request.Cookies.TryGetValue($"postNews_{id}", out _))
                {
                    //countviewnews = news.CountView--;

                    //Response.Cookies.Delete($"postNews_{id}");
                    Response.Cookies.Append($"postNews_{id}", "ViewNews", new CookieOptions { Expires = DateTime.Now.AddDays(30) });
                    countviewnews = news.CountView++;
                    _gNews.Update(news);
                }
            }
            catch (Exception)
            {

                 StatusCode(404);
            }


        }
        [Route("addcommentNews")]
        [HttpPost]
        public IActionResult addcommentNews(string userid = null, string Newsid = null, string CMText = "")
        {
            CMText = CMText.SA();
            NewsComment CM = new NewsComment
            {
                comment = CMText,
                IsAllow = false,
                idAuthor = _gNews.GetById(int.Parse(Newsid)).author,
                Date = DateTime.Now,
                idC = int.Parse(Newsid),
                idU = int.Parse(userid),
                IsVisit = false

            };

            _gNewsComment.Insert(CM);

            return View("showcommentNews", _news.GetAllNewsComment(CM.idC, 1));
        }
        [Route("showcommentNews/{Newsid}/{pageid?}")]
        public IActionResult showcommentNews(int Newsid, int pageid = 1)
        {
            return View(_news.GetAllNewsComment(Newsid, pageid));
        }

        [Route("MoreNews")]
        public IActionResult MoreNews(int pageid = 1, string filtertitel = null, string tag = null, string author = null)
        {
            ViewBag.filtertitel = filtertitel;
            ViewBag.tag = tag;
            ViewBag.author = author;

            if (author != null)
            {
                ViewBag.author = author;
            }
            else
            {
                ViewBag.author = null;
            }

            return View(_news.GetAllNews(pageid, filtertitel, tag, 7, false, author));
        }

        [Route("News/{id}/{string?}")]
        public IActionResult News(int id)
        {
            var news = _gNews.GetById(id);
            if (news != null)
            {
                //news.CountView++;
                Viewnews(news.IdNews);
                _gNews.Update(news);
            }
            return View(news);
        }

        [Route("N/{id}")]
        public IActionResult ShowShortNews(string id)
        {
            var News = _gNews.GetEntity(p => p.ShortKey == id);
            if (News != null)
            {
                Viewnews(News.IdNews);
                _gNews.Update(News);
                Uri uri = new Uri("http://geolearnr.ir/News/" + News.IdNews);

                //Uri uri = new Uri("https://localhost:44306/News/" + News.IdNews);


                var s = uri.AbsoluteUri;
                return Redirect(uri.AbsoluteUri);
            }
            return StatusCode(404);
        }
        #endregion

        #region page
        [Route("Page/{id}/{titel?}")]
        public IActionResult Page(int id)
        {
            var page = _gPage.GetById(id);
            ViewPage(page.Id);
            _gPage.Update(page);
            return View(_gPage.GetById(id));
        }

        public void ViewPage(int id)
        {
           

            try
            {
                var Page = _gPage.GetById(id);
                var countviewPage = Page.CountView;
                if (!Request.Cookies.TryGetValue($"postPage_{id}", out _))
                {
                    //countviewPage = Page.CountView--;
                    //_gPage.Update(Page);
                    //Response.Cookies.Delete($"postPage_{id}");


                    Response.Cookies.Append($"postPage_{id}", "ViewPage", new CookieOptions { Expires = DateTime.Now.AddDays(90) });
                    countviewPage = Page.CountView++;
                    _gPage.Update(Page);
                }
            }
            catch (Exception)
            {
                 StatusCode(404);
            }

        }

        #endregion

        #region filedownload


        [Route("FileDownload/FDDownload/{id}")]
        public IActionResult FDDownload(int id)
        {
            try
            {
                var file = _gFileDownload.GetById(id);
                var path = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\FileDownload\File",
                    file.file);
                if (!file.Lock)
                {
                    var filebyte = System.IO.File.ReadAllBytes(path);
                    return File(filebyte, "application/force-download", file.file);
                }
                if (User.Identity.IsAuthenticated)
                {
                    if (file.Lock == true || _IFileDownload.IsBuyFileDownloaduser(User.Identity.Name, file.Id))
                    {
                        var filebyte = System.IO.File.ReadAllBytes(path);
                        return File(filebyte, "application/force-download", file.file);
                    }
                }
                return StatusCode(404);
            }
            catch (Exception)
            {

                return StatusCode(404);
            }
        }


        [Route("MoreFileDownload")]
        public IActionResult MoreFileDownload(int idpage = 1, string titel = null, string tag = null, string mony = null, string term = null, string author = null)
        {

            ViewBag.titel = titel;
            ViewBag.tag = tag;
            if (author != null)
            {
                ViewBag.author = author;
            }
            else
            {
                ViewBag.author = null;
            }

            ViewBag.mony = mony;
            return View(_IFileDownload.GetAllFileDownload(idpage, titel, tag, 7, ViewBag.author, ViewBag.mony));

        }


        [Route("FileDownload/{id}/{string?}")]
        public IActionResult FileDownload(int id)
        {
            try
            {
                var fd = _gFileDownload.GetById(id);
                if (fd != null)
                {
                    //news.CountView++;
                    ViewFiledownload(fd.Id);
                    _gFileDownload.Update(fd);
                }
                return View(fd);
            }
            catch (Exception)
            {

                return StatusCode(404);
            }
            
        }

        [Route("FD/{id}")]
        public IActionResult FD(string id)
        {
            var fd = _gFileDownload.GetEntity(p => p.ShortKey == id);
            if (fd != null)
            {
                ViewFiledownload(fd.Id);
                _gFileDownload.Update(fd);
                Uri uri = new Uri("http://geolearnr.ir/FileDownload/" + fd.Id);
                //Uri uri = new Uri("https://localhost:44306/FileDownload/" + fd.Id);
                var s = uri.AbsoluteUri;
                return Redirect(uri.AbsoluteUri);
            }
            return StatusCode(404);
        }

        public void ViewFiledownload(int id)
        {
            var fd = _gFileDownload.GetById(id);
            var countviewpostFileDownload = fd.view;
            if (!Request.Cookies.TryGetValue($"postFileDownload_{id}", out _))
            {
                //countviewpostFileDownload = fd.View--;
                //Response.Cookies.Delete($"postFileDownload_{id}");
                Response.Cookies.Append($"postFileDownload_{id}", "ViewFileDownload", new CookieOptions { Expires = DateTime.Now.AddDays(90) });
                countviewpostFileDownload = fd.view++;
                _gFileDownload.Update(fd);
            }

            

        }
        #endregion





    }
}
