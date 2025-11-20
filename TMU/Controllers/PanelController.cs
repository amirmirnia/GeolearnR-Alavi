using Core.TMU.Convertor;
using Core.TMU.FileSite;
using Core.TMU.Genarator;
using Core.TMU.Img;
using Core.TMU.Security;
using Core.TMU.Sender;
using Core.TMU.Service.ITMUService;
using Core.TMU.Service.TMUService;
using Data.TMU.Context;
using Data.TMU.Model;
using Data.TMU.Model.Image;
using Data.TMU.Model.Menu;
using Data.TMU.Model.Nav;
using Data.TMU.Model.News;
using Data.TMU.Model.Slider;
using Data.TMU.Model.Page;
using System;
using Data.TMU.Permissions;
using Data.TMU.User;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using Data.TMU.Model.Course;
using Data.TMU.Model.Wallet;
using System.Text.Json;
using SharpCompress.Archives;
using ShopWebFormV3.Models;
using Data.TMU.Model.Discount;
using System.Globalization;
using Data.TMU.Model.ImageServer;
using Data.TMU.Model.FileDownload;
using Data.TMU.Model.baner;

namespace TMU.Controllers
{
    [Authorize]
    [AutoValidateAntiforgeryToken]
    [RequestSizeLimit(2_147_483_648)]
    [RequestFormLimits(MultipartBodyLengthLimit = 2_147_483_648)]
    public class PanelController : Controller
    {
        private readonly ISession _session;
        private IUser _User;
        private IPermision _permision;
        private IViewRenderService _renderService;
        private INews _news;
        private IDiscount _discount;
        private IDiscount _Discount;
        private IPage _Page;
        private IFDownload _IFileDownload;
        private IGeneric<CourseComment> _gCourseComment;
        private IGeneric<NewsComment> _gNewsComment;
        private IGeneric<DisCount> _gDisCount;
        private IHttpContextAccessor _accessor;
        private IGeneric<News> _gNews;
        private IGeneric<baner> _gbaner;
        private IGeneric<User> _gUser;
        private ICourse _Course;
        private IImageS _iimageS;
        private IGeneric<ImageServer> _gimageS;
        private IGeneric<Course> _gCourse;
        private IGeneric<Wallet> _gwallet;
        private IGeneric<FileCourse> _gFileCourse;
        private IGeneric<FileDownload> _gFileDownload;
        private IGeneric<FileNews> _gFileNews;
        private IGeneric<FilePage> _gFilePage;
        private IGeneric<UserCourse> _gusercourse;
        private IGeneric<Menu> _gMenu;
        private IGeneric<Data.TMU.Model.Page.Page> _gPage;
        private IGeneric<ImagePage> _gImagePage;
        private IGeneric<Slider> _gSlider;
        private ISlider _Slider;
        private IGeneric<Navbar> _gNavbar;
        private IGeneric<Role> _grole;
        private Imenu _Menu;
        private INavbar _Navbar;
        public PanelController(IHttpContextAccessor httpContextAccessor, IGeneric<baner> gbaner, IDiscount discount, IFDownload IFileDownload, IGeneric<FileDownload> gFileDownload, IGeneric<CourseComment> gCourseComment, IGeneric<ImageServer> gimageS, IGeneric<DisCount> gDisCount, IGeneric<Slider> gSlider, IDiscount Discount, ISlider Slider, IImageS iimageS, IGeneric<NewsComment> gNewsComment, IUser User, IGeneric<Wallet> gwallet, IGeneric<Role> grole, IGeneric<FileCourse> gFileCourse, ICourse Course, IGeneric<Course> gCourse, IPermision permision, IViewRenderService renderService, INews news, IGeneric<FilePage> gFilePage, IGeneric<News> gNews, IGeneric<FileNews> gFileNews, IGeneric<Menu> gMenu, Imenu Menu, IGeneric<Data.TMU.Model.Page.Page> gPage, IPage Page, INavbar Navbar, IGeneric<Navbar> gNavbar, IGeneric<User> gUser, IGeneric<ImagePage> gImagePage, IGeneric<UserCourse> gusercourse)
        {
            _gwallet = gwallet;
            _gFileDownload = gFileDownload;
            _news = news;
            _gbaner= gbaner;
            _User = User;
            _discount = discount;
            _IFileDownload = IFileDownload;
            _gDisCount = gDisCount;
            _gCourse = gCourse;
            _gFileCourse = gFileCourse;
            _Discount = Discount;
            _grole = grole;
            _gUser = gUser;
            _iimageS = iimageS;
            _gimageS = gimageS;
            _gCourseComment = gCourseComment;
            _gNewsComment = gNewsComment;
            _permision = permision;
            _Course = Course;
            _renderService = renderService;
            _gFileNews = gFileNews;
            _gFilePage = gFilePage;
            _gImagePage = gImagePage;
            _gSlider = gSlider;
            _Slider = Slider;
            _gNews = gNews;
            _gMenu = gMenu;
            _Menu = Menu;
            _gPage = gPage;
            _Page = Page;
            _Navbar = Navbar;
            _gNavbar = gNavbar;
            _gusercourse = gusercourse;

            _session = httpContextAccessor.HttpContext.Session;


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
            //ViewBag.AllUser = _User.GetAllUser(1, null, null, null, null, 6);
            return View();
        }

        #region baner
        [permissionChecker(3)]
        [Route("panel/listbaner")]
        public IActionResult listbaner()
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
            return View(_gbaner.GetAll());
        }

        [permissionChecker(3)]
        [Route("panel/Creatbaner")]
        public IActionResult Creatbaner()
        {
            return View();
        }

        [permissionChecker(3)]
        [Route("panel/Creatbaner")]
        [HttpPost]
        public IActionResult Creatbaner(baner model, IFormFile? fileimg)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (_gbaner.GetEntity(p=>p.typebaner==model.typebaner)!=null)
            {
                TempData["Notification"] = $"در موقعیت مورد نظر قبلا بنری ثبت شد";
                return RedirectToAction("Listbaner");
            }
            if (fileimg != null)
            {

                var image = SaveImage.SaveImageNews(fileimg, "wwwroot/Img/baner");
                model.img = image.Item2;
            }
            if (model.dateEnd!=null)
            {
                model.dateEnd = PersianDateExtensionMethods.samshitomiladi((model.dateEnd).ToString());
            }
          
            _gbaner.Insert(model);
            TempData["Notification"] = $"بنر {model.Titelbaner} با موفقیت ثبت شد";
            return RedirectToAction("Listbaner");
        }
        [permissionChecker(3)]
        [Route("panel/Updatebaner/{id?}")]
        public IActionResult Updatebaner(int id)
        {
            var t = _gbaner.GetById(id);
            return View(t);
        }

        [permissionChecker(3)]
        [Route("panel/Updatebaner/{id?}")]
        [HttpPost]
        public IActionResult Updatebaner(baner model, IFormFile? fileimg)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            
            if (fileimg != null)
            {
                var image = SaveImage.SaveImageNews(fileimg, "wwwroot/Img/baner");
                DeleteImage.Deleteimage(model.img, "wwwroot/Img/baner");
                model.img = image.Item2;
            }
            model.dateEnd = PersianDateExtensionMethods.samshitomiladi((model.dateEnd).ToString());
            _gbaner.Update(model);
            TempData["Notification"] = $"بنر {model.Titelbaner} با موفقیت ویرایش شد";
            return RedirectToAction("Listbaner");
        }

        [permissionChecker(3)]
        [Route("panel/Deletebaner/{id}")]
        public IActionResult Deletebaner(int id)
        {
            var model = _gbaner.GetById(id);  
            if (model != null)
            {
                
                    DeleteImage.Deleteimage(model.img, "wwwroot/Img/baner");
                    _gbaner.Delete(model.Idbaner);
                
            }
            return Redirect("/panel/Listbaner");
        }
        #endregion
        #region chat
        [Route("panel/Chat")]
        public IActionResult Chat()
        {
            return View();
        }
        [Route("panel/Chat")]
        [HttpPost]
        public IActionResult Chat(bool radiostackedRoleid)
        {
            return View();
        }
        #endregion

        #region rejisteruser whit admin
        [permissionChecker(4)]
        [Route("panel/registerUser")]
        public IActionResult registerUser()
        {
            return View();
        }
        [permissionChecker(4)]
        [Route("panel/registerUser")]
        [HttpPost]
        public IActionResult registerUser(registerUser user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }
            if (!_User.ComparePassword(user.Password, user.RePassword))
            {
                ModelState.AddModelError("Password", "کلمه عبور با تکرار کلمه عبور همخوانی ندارد");
                return View(user);
            }
            if (_User.IsExistEmail(user.Email))
            {
                ModelState.AddModelError("Email", "همچین ایمیلی قبلا ثبت نام شده است");
                return View(user);
            }
            if (_User.IsExistEmail(user.Mobile))
            {
                ModelState.AddModelError("Mobile", "همچین شماره همراهی قبلا ثبت نام شده است");
                return View(user);
            }
            User AddUser = new User()
            {
                Email = user.Email,
                FullName = user.FullName,
                Mobile = user.Mobile,
                Password = (user.Password).EncodePasswordMd5(),
                RegisterDate = DateTime.Now,
                IsActive = false,
                IdCode = user.IdCode,
                ActiveCode = Code.UniqCode(),
                UserAvatar = "DefultAvatar.jpg",
                post = "0"

            };
            _User.AddUser(AddUser);
            //Unit.Save();
            string Body = _renderService.RenderToStringAsync("_ActiveEmail", user);
            SendEmail.Send(user.Email, "فعال سازی پنل سایت GeoLearnR ", Body);
            TempData["Notification"] = $"پنل  {user.FullName} با موفقیت ایجاد شد";
            return RedirectToAction("listuser");

        }


        [permissionChecker(4)]
        [Route("panel/SendActiveAccount")]
        public IActionResult SendActiveAccount(string ACCode)
        {
            var user = _gUser.GetEntity(p => p.ActiveCode == ACCode);
            if (user != null)
            {
                var Body = _renderService.RenderToStringAsync("_ActiveEmail", user);
                SendEmail.Send(user.Email, "فعال سازی پنل سایت GeoLearnR ", Body);
            }
            return Redirect("/Panel/listuser");

        }



        [permissionChecker(4)]
        [ActionName("ListUser")]
        [Route("panel/ListUser")]
        public IActionResult ListUser(List<string> checkdelete, string IdActive = "none", int pageid = 1, string filterfullname = null, string email = null, string filteridcode = null, string tag = null, bool isdelete = false)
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
            if (isdelete)
            {
                return View(_User.GetAllUser(pageid, filterfullname, email, filteridcode, tag, 8, isdelete));
            }
            if (IdActive != "none")
            {
                _User.ActiveUserIdCode(IdActive);
            }
            if (checkdelete.Count() != 0)
            {
                _User.DeleteListUser(checkdelete);
            }
            ViewBag.filterfullname = filterfullname;
            ViewBag.filteridcode = filteridcode;
            ViewBag.filteremail = email;
            ViewBag.AllUser = _User.GetAllUser(pageid, null, null, null, null, 10, isdelete);
            return View(_User.GetAllUser(pageid, filterfullname, email, filteridcode, tag, 8, isdelete));
        }

        [permissionChecker(4)]
        [Route("panel/DeleteListUser/{codeid}")]
        public IActionResult DeleteListUser(List<string> checkdelete, string codeid)
        {
            if (checkdelete.Count != 0)
            {
                _User.DeleteListUser(checkdelete);
            }
            else
            {
                _User.DeleteUser(codeid);
            }
            return Redirect("/Panel/listuser");
        }
        [permissionChecker(4)]
        [Route("panel/RestoreListUser/{codeid}")]
        public IActionResult RestoreListUser(List<string> checkdelete, string codeid)
        {
            if (checkdelete.Count != 0)
            {
                _User.DeleteListUser(checkdelete);
            }
            else
            {
                var user = _gUser.GetById(_User.getPkId(codeid));
                user.IsDelete = false;
                _gUser.Update(user);
            }
            return Redirect("/Panel/listuser");
        }

        [permissionChecker(4)]
        [Route("panel/Resetpassworduser")]
        public IActionResult Resetpassworduser(string idcode)
        {
            ViewBag.idcode = idcode;
            return View();
        }

        [permissionChecker(4)]
        [Route("panel/Resetpassworduser")]
        [HttpPost]
        public IActionResult Resetpassworduser(ChangePasswordUserViewModel model, string idcode)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = _User.FindUser(idcode);
            if (!_User.ComparePassword(model.NewPassword, model.ConfarinPassword))
            {
                ModelState.AddModelError("Password", "کلمه عبور با تکرار کلمه عبور همخوانی ندارد");
                return View(model);
            }
            user.Password = model.NewPassword.EncodePasswordMd5();
            _User.UpdateUser(user);
            TempData["Notification"] = $"پسورد {user.FullName} با موفقیت تغییر یافت";
            return RedirectToAction("listuser");
        }
        #endregion

        #region profile


        [Route("panel/profilesettings")]
        public IActionResult profilesettings(string idcode)
        {
            ViewBag.Role = new SelectList(_permision.GetRole(), "Value", "Text");
            var user = _User.FindUserForUpdate(User.Identity.Name);
            if (idcode != null)
            {
                user = _User.FindUserForUpdate(idcode);
                ViewBag.isEnabelpost = true;

            }
            else
            {
                ViewBag.isEnabelpost = false;
            }
            return View(user);
        }

        [HttpPost]
        [Route("panel/profilesettings")]
        public IActionResult profilesettings(UpdateregisterViewModel updateregister, IFormFile? file)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Role = new SelectList(_permision.GetRole(), "Value", "Text");
                return View(updateregister);
            }
            var user = _User.FindUser(updateregister.IdCode);
            user.CodePerseneli = (_User.FindUser(updateregister.IdCode)).ToString();
            user.Email = updateregister.Email;
            user.FullName = updateregister.FullName;
            user.Mobile = updateregister.Mobile;
            if (updateregister.post != "0")
            {

                user.post = updateregister.post;
                user.post = updateregister.post;
                user.level = _permision.GetRoleById(int.Parse(updateregister.post)).Level;//پست همان رول ای دی است
                List<int> listrole = new List<int>()
                {
                    int.Parse(updateregister.post)
                };
                AddUserRoles(user.IdCode, listrole);
            }
            else
            {
                _permision.DeleteAllRoleUser(_User.FindUser(updateregister.IdCode).Id);
                user.level = "0";
                user.post = "0";

            }
            user.CodePerseneli = updateregister.CodePerseneli;
            if (user.CodePerseneli != updateregister.CodePerseneli || updateregister.CodePerseneli == null)
            {
                if (_User.FindUserwhitcodeperseneli(updateregister.CodePerseneli) || updateregister.CodePerseneli == null)
                {
                    ModelState.AddModelError("CodePerseneli", "در وارد کردن کد پرسنلی دقت نمایید");
                    ViewBag.Role = new SelectList(_permision.GetRole(), "Value", "Text");
                    return View(updateregister);
                }
            }

            //user.level = updateregister.level;
            if (file != null)
            {
                if (file.Isimage())
                {
                    user.UserAvatar = SaveImage.SaveImageProfile(file, user.UserAvatar, "wwwroot/Img/Userprofile").Item2;
                }
                else
                {
                    ModelState.AddModelError("UserAvatar", "فایل را درست انتخاب کنید");
                }
            }
            _User.UpdateUser(user);
            //Logout();
            TempData["Notification"] = $"اطلاعات {user.FullName} با موفقیت ویرایش شد";
            return RedirectToAction("Index");

        }
        [Route("panel/ResetPassword")]
        public IActionResult ResetPassword()
        {
            return View();
        }
        [HttpPost]
        [Route("panel/ResetPassword")]
        public IActionResult ResetPassword(ChangePasswordViewModel changePassword)
        {

            if (!ModelState.IsValid)
            {
                return View(changePassword);
            }
            var user = _User.FindUser(User.Identity.Name);

            if (changePassword.OldPassword.EncodePasswordMd5() != user.Password)
            {
                ModelState.AddModelError("OldPassword", "کلمه عبور قدیمی را درست وارد کنید");
                return View(changePassword);
            }

            if (!_User.ComparePassword(changePassword.NewPassword, changePassword.ConfarinPassword))
            {
                ModelState.AddModelError("Password", "کلمه عبور با تکرار کلمه عبور همخوانی ندارد");
                return View(user);
            }
            user.Password = changePassword.NewPassword.EncodePasswordMd5();
            _User.UpdateUser(user);
            Logout();
            ViewBag.IsResetpassword = true;
            return Redirect("/Login?IsResetpassword=true");

        }
        #endregion
        #region irankishtejarat

        #endregion


        #region comment

        [permissionChecker(1)]
        [Route("panel/CommentCourse/{id?}")]
        public IActionResult CommentCourse(int id, int pageid = 1)
        {
            ViewBag.idCourse = id;
            return View(_Course.GetAllCourseComment(id, pageid));
        }
        [permissionChecker(1)]
        [Route("panel/AnswercommentCourse/{idcomment?}")]
        public IActionResult AnswercommentCourse(int idcomment)
        {
            //visit
            var comment = _gCourseComment.GetById(idcomment);
            comment.User = _gUser.GetById(comment.idU);
            comment.IsVisit = true;
            _gCourseComment.Update(comment);
            return View(comment);
        }
        [permissionChecker(1)]
        [Route("panel/DeletecommentCourse/{idcomment?}")]
        public IActionResult DeletecommentCourse(int idcomment)
        {
            //visit
            var comment = _gCourseComment.GetById(idcomment);
            var listparentcommentcourse = _Course.GetParentCourseComment(idcomment);
            if (listparentcommentcourse.Count != 0)
            {
                foreach (var item in listparentcommentcourse)
                {
                    _gCourseComment.Delete(item.Id);
                }
            }

            _gCourseComment.Delete(comment);
            return Redirect($"/panel/Commentcourse?id={comment.idC}");
        }
        [Route("addcommentCourseAnswer")]
        [HttpPost]
        public IActionResult addcommentCourseAnswer(string userid = null, int Parentid = 0, string Courseid = null, string CMText = "")
        {
            var comment = _gCourseComment.GetById(Parentid);
            if (comment != null)
            {
                comment.IsVisit = true;
                comment.IsAllow = true;
                _gCourseComment.Update(comment);
            }


            CMText = CMText.SA();
            CourseComment CM = new CourseComment
            {
                comment = CMText,
                IsAllow = true,
                Date = DateTime.Now,
                idC = int.Parse(Courseid),
                idU = int.Parse(userid),
                Parentid = Parentid

            };
            _gCourseComment.Insert(CM);

            return Redirect("/panel/CommentCourse?id=" + Courseid);
        }

        #endregion



        #region permition role
        [permissionChecker(4)]
        [Route("panel/GetInfopermitionRole")]
        public IActionResult GetInfopermitionRole(int radiostackedRoleid)
        {
            ViewData["Role"] = _permision.GetAllRole();
            ViewData["Permision"] = _permision.GetAllPermission();
            //ViewData["Permisionselect"] = _permision.GetpermissionWhitRoleId(radiostackedRoleid);

            return View();
        }

        [permissionChecker(4)]
        [Route("panel/permision")]
        public IActionResult permision()
        {
            Getinfopagepermistion();
            return View();
        }

        [permissionChecker(4)]
        [Route("panel/permision")]
        [HttpPost]
        public IActionResult permision(List<int> SelectListItem, string NameRole, Role role, int radiostackedRoleid, bool DeleteRole, bool final, bool PPrint, bool EndP, bool Signuchure)
        {

            if (radiostackedRoleid != 0)
            {

                Getinfopagepermistion();
                ViewData["Permisionselect"] = _permision.GetpermissionWhitRoleId(radiostackedRoleid);
                ViewBag.roleid = radiostackedRoleid;
                ViewBag.RoleSelect = _permision.GetRoleById(radiostackedRoleid);
                ViewBag.Isfinal = _permision.GetRoleById(radiostackedRoleid).Finalapproval;//تایید نهایی
                ViewBag.EndProcess = _permision.GetRoleById(radiostackedRoleid).EndProcess;//چرخه اخر
                ViewBag.Signuchure = _permision.GetRoleById(radiostackedRoleid).Signuchure;//امضا
                ViewBag.Checkout = _permision.GetRoleById(radiostackedRoleid).Checkout;//Gis
                ViewBag.IsPermissionPrint = _permision.GetRoleById(radiostackedRoleid).PermissionPrint;// سطح 1 -کارشناس

                return View(_permision.GetRoleById(radiostackedRoleid));
            }
            //کارشناس gis است
            if (SelectListItem.Contains(7))
            {
                role.Checkout = true;
            }
            else
            {
                role.Checkout = false;
            }

            if (int.Parse(role.Level) > _permision.GetMaxLevel() + 1)
            {
                ModelState.AddModelError("RoleTitle", "سطح را زیاد انتخاب کرده اید");
                Getinfopagepermistion();
                return View();
            }
            if (_permision.GetRoleWhitLevel(role.Level) == true && role.RoleId == null)
            {
                ModelState.AddModelError("RoleTitle", "چنین سطحی قبلا تعریف شده است عدد سطح را تغییر دهید");
                Getinfopagepermistion();
                return View();
            }
            else
            {
                if (EndP == true)
                {
                    role.EndProcess = true;
                }
                if (Signuchure == true)
                {
                    role.Signuchure = true;
                }
                if (final == true)
                {
                    if (_permision.IsTrueFinalaproval())
                    {

                        _permision.GetFinalRole().Finalapproval = final;

                    }
                    if (_permision.GetPermitionPrintRole() != null)
                    {
                        if (int.Parse(_permision.GetPermitionPrintRole().Level) < int.Parse(role.Level))
                        {
                            role.Finalapproval = final;
                        }
                        else
                        {
                            ModelState.AddModelError("RoleTitle", "سطح تایید کننده دستور کار باید بالاتر از تایید کننده نهایی باشد");
                            Getinfopagepermistion();
                            return View();

                        }
                    }
                    else
                    {
                        ModelState.AddModelError("RoleTitle", "تایید کننده نهایی در سیتم ابتدا باید ثبت شود");
                        Getinfopagepermistion();
                        return View();

                    }


                }
                if (PPrint == true)
                {
                    if (_permision.IsTruePermitionPrint())
                    {
                        _permision.GetPermitionPrintRole().PermissionPrint = PPrint;

                    }
                    if (_permision.GetFinalRole() != null)
                    {
                        if (int.Parse(_permision.GetFinalRole().Level) > int.Parse(role.Level))
                        {
                            role.PermissionPrint = PPrint;
                        }
                        else
                        {
                            ModelState.AddModelError("RoleTitle", "سطح تایید کننده دستور کار باید کمتر از تایید کننده نهایی باشد");
                            Getinfopagepermistion();
                            return View();
                        }
                    }
                    else
                    {
                        role.PermissionPrint = PPrint;
                    }



                }

                if (role == null)
                {
                    int RoleId = _permision.CreatRole(new Role
                    {
                        RoleTitle = NameRole,
                        IsDelete = false,

                    });


                    _permision.AddPermission(SelectListItem, RoleId);
                }
                else
                {
                    if (DeleteRole != true)
                    {
                        if (!string.IsNullOrEmpty(role.RoleTitle))
                        {
                            _permision.UpdateRoleTask(role);
                            //_grole.Update(role)
                            _permision.UpdatePermissionRole(SelectListItem, role.RoleId);
                        }
                        else
                        {
                            ModelState.AddModelError("RoleTitle", "نام نقش را درست وارد کنید.");

                        }
                    }
                    else
                    {
                        if (_User.IsExistPost(role.RoleId) != true)
                        {
                            var u = _permision.GetRoleById(role.RoleId);
                            u.IsDelete = true;
                            _permision.UpdateRoleTask(u);
                            //_permision.DeleteRole(role);
                        }

                    }


                }
                Getinfopagepermistion();
                return Redirect("/panel/permision");
            }
        }

        //[permissionChecker(1)]
        //[Route("panel/AccesslevelUser")]
        //public IActionResult AccesslevelUser(string urlidcode)
        //{
        //    ViewBag.idcode = urlidcode;
        //    ViewData["roleuser"] = _permision.GetRoleUserWhitRoleId(_User.getPkId(urlidcode));
        //    return View(_permision.GetAllRole());
        //}

        //[permissionChecker(1)]
        //[Route("panel/AccesslevelUser")]
        //[HttpPost]
        //public IActionResult AccesslevelUser(string idcode, List<int> SelectListItem)
        //{

        //    _permision.AddRole(SelectListItem, _User.getPkId(idcode));
        //    var level = "";
        //    foreach (var item in SelectListItem)
        //    {
        //        level += _permision.GetlevelRole(item) + "-";
        //    }
        //    _User.InsertLevelUser(level, idcode);

        //    return Redirect("ListUser");
        //}


        #endregion

        #region course

        [Route("AddcourseUser")]
        [HttpPost]
        public async Task<IActionResult> AddcourseUser(string Shortkey, string Allpricecource, string finalprice, string type, string offdiscount, int id = 1, string Pardakt = "bank")
        {
            if (Pardakt == "wallet")
            {
                if (await _User.Ismonyinwallet(int.Parse(finalprice), User.Identity.Name) == false)
                {

                    return Redirect("/panel/Wallet");
                }
                else
                {
                    int idwalet = await _User.AddWallet(int.Parse(finalprice), true, User.Identity.Name, "برداشت از کیف پول", Shortkey, TypeId: 2, offdiscount, Allpricecource, type);//shortkey:25fd-87tg    type:fd-course

                    string[] ListType = SpelitTag.tag(_gwallet.GetById(idwalet).Type);//تعین نوع محصول
                    int i = 0;
                    foreach (var item in SpelitTag.tag(_gwallet.GetById(idwalet).CourseId))
                    {
                        if (item != "" && ListType[i]=="course")
                        {
                            
                            _Course.AddCoursUser(User.Identity.Name, _gCourse.GetEntity(p => p.ShortKey == item).Id);
                        }
                        if (item != "" && ListType[i] == "FD")
                        {
                            _IFileDownload.AddFileDownloadUser(User.Identity.Name, _gFileDownload.GetEntity(p => p.ShortKey == item).Id);
                        }
                        i++;
                    }
                    return Redirect("/panel/Wallet");
                }
            }
            if (Pardakt == "bank")
            {
                var idwallet = _User.AddWallet(int.Parse(finalprice), false, User.Identity.Name, "خرید مستقیم از درگاه", Shortkey, TypeId: 1, offdiscount, Allpricecource, type);

                //    //var payment = new ZarinpalSandbox.Payment(int.Parse(finalprice));
                //    ////var res = payment.PaymentRequest("خرید دوره", $"https://localhost:44306/PaymentFactorZarinpal/{idwallet}/{id}", _User.FindUser(User.Identity.Name).Email, _User.FindUser(User.Identity.Name).Mobile);
                //    //var res = payment.PaymentRequest("خرید دوره", $"https://geolearnr.ir/PaymentFactorZarinpal/{idwallet}/{id}", _User.FindUser(User.Identity.Name).Email, _User.FindUser(User.Identity.Name).Mobile);


                //    //if (res.Result.Status == 100)
                //    //{
                //    //    return Redirect("https://sandbox.zarinpal.com/pg/StartPay/" + res.Result.Authority);
                //    //}
                //tejarat
                IPGDataModel ipgdata = new IPGDataModel();
                ipgdata.Amount = long.Parse(finalprice);
                ipgdata.IDWallet = await idwallet;
                string serializedData = Newtonsoft.Json.JsonConvert.SerializeObject(ipgdata);
                TempData[User.Identity.Name] = serializedData;
                return RedirectToAction("Index", "Payment");

            }

            return Redirect("/panel/Wallet");
        }




        [Route("panel/ListcoursUser")]
        public IActionResult ListcoursUser(int pageid = 1)
        {
            return View(_Course.GetAllCourseUser(pageid, 7, User.Identity.Name));
        }

        [permissionChecker(1)]
        [ActionName("Listcourse")]
        [Route("panel/Listcourse")]
        public IActionResult Listcourse(int pageid = 1, string filtertitel = null, string tag = null)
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
            ViewBag.filtertitel = filtertitel;
            ViewBag.tag = tag;
            return View(_Course.GetAllCourse(pageid, filtertitel, tag, 7, User.Identity.Name));
        }
        [permissionChecker(1)]
        [Route("panel/creatcourse")]
        public IActionResult creatcourse()
        {
            return View();
        }

        [permissionChecker(1)]
        [Route("panel/creatcourse")]
        [HttpPost]
        public IActionResult creatcourse(Course model, IFormFile? fileimg, IFormFile? fileDemo)
        {

            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }
                model.Description = model.Description.SA();
                if (fileDemo != null)
                {

                    var file = Save.SaveFile(fileDemo, "wwwroot/video/CourseDemo", model.name);
                    model.DemoFile = file.Item2;
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/video/CourseDemo", file.Item2);
                    if (Path.GetExtension(path) == ".rar")
                    {
                        var archiv = ArchiveFactory.Open(path);
                        foreach (var item in archiv.Entries)
                        {
                            if (Path.GetExtension(item.Key) == ".mp4")
                            {
                                item.WriteTo(System.IO.File.Create(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/video/CourseDemo", file.Item2.Replace(".rar", ".mp4"))));
                            }
                        }
                        model.DemoFile = file.Item2.Replace(".rar", ".mp4");
                    }

                }
                if (fileimg != null)
                {

                    var image = SaveImage.SaveImageNews(fileimg, "wwwroot/Img/course/Org");
                    convertorimage.Image_resize("wwwroot/Img/course/Org/" + image.Item2, "wwwroot/Img/course/thum/" + image.Item2, 500);
                    model.img = image.Item2;
                }
                var key = ShortLink.Make(4);
                while (_Course.IsShortKey(key))
                {
                    key = ShortLink.Make(4);
                }
                model.ShortKey = key;
                _gCourse.Insert(model);
                TempData["Notification"] = $"دوره {model.name} با موفقیت ثبت شد";
                return RedirectToAction("Listcourse");
            }
            catch (Exception)
            {
                TempData["Notification"] = $"مشکل در ثبت دوره";
                return RedirectToAction("Listcourse");
            }

        }
        [permissionChecker(1)]
        [Route("panel/Updatecourse/{id?}")]
        public IActionResult Updatecourse(int id)
        {
            var t = _gCourse.GetById(id);
            return View(t);
        }

        [permissionChecker(1)]
        [Route("panel/Updatecourse/{id?}")]
        [HttpPost]
        public IActionResult Updatecourse(Course model, IFormFile? fileimg, IFormFile? fileDemo, bool CheckdeleteDemofile)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }
                model.Description = model.Description.SA();
                if (CheckdeleteDemofile == true)
                {
                    if (IsExist.ExistFile(model.DemoFile, "wwwroot/video/CourseDemo"))
                    {
                        Delete.DeleteFile(model.DemoFile, "wwwroot/video/CourseDemo");
                    }
                    model.DemoFile = null;
                }
                if (fileDemo != null)
                {
                    if (IsExist.ExistFile(model.DemoFile, "wwwroot/video/CourseDemo"))
                    {
                        Delete.DeleteFile(model.DemoFile, "wwwroot/video/CourseDemo");
                    }
                    var file = Save.SaveFile(fileDemo, "wwwroot/video/CourseDemo", model.name);
                    model.DemoFile = file.Item2;
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/video/CourseDemo", file.Item2);
                    if (Path.GetExtension(path) == ".rar")
                    {
                        var archiv = ArchiveFactory.Open(path);
                        foreach (var item in archiv.Entries)
                        {
                            if (Path.GetExtension(item.Key) == ".mp4")
                            {
                                item.WriteTo(System.IO.File.Create(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/video/CourseDemo", file.Item2.Replace(".rar", ".mp4"))));
                            }
                        }
                        model.DemoFile = file.Item2.Replace(".rar", ".mp4");
                    }


                }
                if (fileimg != null)
                {
                    var image = SaveImage.SaveImageNews(fileimg, "wwwroot/Img/course/Org");
                    convertorimage.Image_resize("wwwroot/Img/course/Org/" + image.Item2, "wwwroot/Img/course/thum/" + image.Item2, 500);
                    DeleteImage.Deleteimage(model.img, "wwwroot/Img/course/Org");
                    DeleteImage.Deleteimage(model.img, "wwwroot/Img/course/thum");
                    model.img = image.Item2;
                }
                _gCourse.Update(model);
                TempData["Notification"] = $"دوره {model.name} با موفقیت ویرایش شد";
                return RedirectToAction("Listcourse");
            }
            catch (Exception)
            {

                TempData["Notification"] = $"مشکل در ویرایش دوره";
                return RedirectToAction("Listcourse");
            }

        }
        [permissionChecker(1)]
        [Route("panel/Deletecourse/{id}")]
        public IActionResult Deletecourse(int id)
        {
            var model = _gCourse.GetById(id);
            if (_Course.GetCoutVideoCourse(id) > 0)
            {
                return Redirect("/panel/Listcourse");
            }
            if (model != null)
            {
                if (_gusercourse.GetEntity(p => p.CourseId == id) == null)//اگر کاربری دوره را داشت پاک نکن
                {
                    DeleteImage.Deleteimage(model.img, "wwwroot/Img/course/Org");
                    DeleteImage.Deleteimage(model.img, "wwwroot/Img/course/thum");
                    if (_gCourseComment.Get(p => p.idC == id) != null)
                    {
                        var idcomments = _Course.GetIdCommentCourse(id);
                        _Course.DeleteAllcommentcourse(idcomments);

                    }
                    _gCourse.Delete(model.Id);
                }
            }
            return Redirect("/panel/Listcourse");
        }

        [permissionChecker(1)]
        [Route("panel/creatVideocourse/{id}/{name?}")]
        public IActionResult creatVideocourse(int id)
        {

            if (_gCourse.GetById(id) == null)
            {
                return Redirect("/panel/Listcourse");
            }

            ViewBag.course = _gCourse.GetById(id);
            ViewBag.countvideocourse = _Course.GetCoutVideoCourse(id);
            return View();
        }
        [Route("panel/creatVideocourse/{id}/{name?}")]
        [HttpPost]
        public async Task<IActionResult> creatVideocourse(FileCourse model, IFormFile? filevideo, IFormFile? fileCode)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.countvideocourse = _Course.GetCoutVideoCourse(model.IdC);
                ViewBag.course = _gCourse.GetById(model.IdC);
                return View(model);
            }
            if (filevideo != null)
            {
                if (!_Course.IsFileExist(model.name))
                {
                    var file = Save.SaveFile(filevideo, "wwwroot/video/Course", model.name);
                    model.file = file.Item2;
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/video/Course", file.Item2);
                    if (Path.GetExtension(path) == ".rar")
                    {
                        var archiv = ArchiveFactory.Open(path);
                        foreach (var item in archiv.Entries)
                        {
                            if (Path.GetExtension(item.Key) == ".mp4")
                            {
                                item.WriteTo(System.IO.File.Create(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/video/Course", file.Item2.Replace(".rar", ".mp4"))));
                            }
                        }
                        model.file = file.Item2.Replace(".rar", ".mp4");
                    }
                }
                else
                {
                    ModelState.AddModelError("name", "همچین نام ویدیویی قبلا  ثبت شده است");
                    ViewBag.course = _gCourse.GetById(model.IdC);
                    return View(model);
                }
                if (fileCode != null)
                {
                    if (!_Course.IsFileExistByPath("wwwroot/video/FileCode", "code" + model.name))
                    {
                        var file = Save.SaveFile(fileCode, "wwwroot/video/FileCode", "code" + model.name);
                        model.fileCode = file.Item2;
                    }
                    else
                    {
                        ModelState.AddModelError("name", "همچین نام کدی قبلا  ثبت شده است");
                        ViewBag.course = _gCourse.GetById(model.IdC);
                        return View(model);
                    }
                }
                _gFileCourse.Insert(model);
                CourseEmail courseEmail = new CourseEmail()
                {
                    author = model.author,
                    Date = model.Date,
                    ShortKey = _gCourse.GetById(model.IdC).ShortKey,
                    TitelC = _gCourse.GetById(model.IdC).Titel,
                    TitelV = model.name
                };
                var Body = _renderService.RenderToStringAsync("_UpdateCourse", courseEmail);
                var listidcodeuserISCourse = await _Course.ListUserRegisterCourse(model.IdC);
                var listEmailUserISCourse = await _Course.ListEmailwhitCodeId(listidcodeuserISCourse);
                foreach (var item in listEmailUserISCourse)
                {
                    await SendEmail.Send(item, $"آپدیت دوره{_gCourse.GetById(model.IdC).Titel}", Body);

                }
            }
            else
            {
                ModelState.AddModelError("file", "فایل را وارد کنید");
                ViewBag.course = _gCourse.GetById(model.IdC);
                return View(model);
            }

            return Redirect("/panel/Listcourse");
        }

        [permissionChecker(1)]
        [Route("panel/ListVideocourse/{id}")]
        public IActionResult ListVideocourse(int id, int pageid = 1, string filtertitel = null)
        {

            if (_gCourse.GetById(id) == null)
            {
                return Redirect("/panel/Listcourse");
            }
            if (!compareuserwhitisAuthorize(_gCourse.GetById(id).author))
            {
                return Redirect("/panel");
            }
            ViewBag.filtertitel = filtertitel;
            ViewBag.course = _gCourse.GetById(id);
            return View(_Course.GetAllVideoCourse(pageid, filtertitel, 8, id));

        }


        [permissionChecker(1)]
        [Route("panel/UpdateVideocourse/{id}/{name?}")]
        public IActionResult UpdateVideocourse(int id)
        {

            if (_gFileCourse.GetById(id) == null)
            {
                return Redirect("/panel/Listcourse");
            }
            ViewBag.countvideocourse = _Course.GetCoutVideoCourse(id);
            return View(_gFileCourse.GetById(id));
        }
        [Route("panel/UpdateVideocourse/{id}/{name?}")]
        [HttpPost]
        public IActionResult UpdateVideocourse(FileCourse model, IFormFile? filevideo, IFormFile? fileCode)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.countvideocourse = _Course.GetCoutVideoCourse(model.IdC);
                return View(model);
            }
            if (fileCode != null)
            {
                if (!_Course.IsFileExistByPath("wwwroot/video/FileCode", "code" + model.name))
                {
                    var file = Save.SaveFile(fileCode, "wwwroot/video/FileCode", "code" + model.name);
                    model.fileCode = file.Item2;
                }
                else
                {
                    Delete.DeleteFile(model.fileCode, "wwwroot/video/FileCode");
                    var file = Save.SaveFile(fileCode, "wwwroot/video/FileCode", "code" + model.name);
                    model.fileCode = file.Item2;

                }

            }
            if (filevideo != null)
            {
                Delete.DeleteFile(model.name, "wwwroot/video/Course");
                var file = Save.SaveFile(filevideo, "wwwroot/video/Course", model.name);
                model.file = file.Item2;
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/video/Course", file.Item2);
                if (Path.GetExtension(path) == ".rar")
                {
                    var archiv = ArchiveFactory.Open(path);
                    foreach (var item in archiv.Entries)
                    {
                        if (Path.GetExtension(item.Key) == ".mp4")
                        {
                            item.WriteTo(System.IO.File.Create(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/video/Course", file.Item2.Replace(".rar", ".mp4"))));
                        }
                    }
                    model.file = file.Item2.Replace(".rar", ".mp4");
                }

            }
            else if (filevideo == null && model.file == null)
            {
                ModelState.AddModelError("file", "فایل را وارد کنید");
                return View(model);
            }

            _gFileCourse.Update(model);

            return Redirect("/panel/ListVideocourse/" + model.IdC);
        }

        [permissionChecker(1)]
        [Route("panel/Deletefilecourse/{id}")]
        public IActionResult Deletefilecourse(int id)
        {
            var model = _gFileCourse.GetById(id);
            if (model != null)
            {
                if (_Course.IsFileExistByPath("wwwroot/video/FileCode", model.fileCode))
                {
                    Delete.DeleteFile(model.fileCode, "wwwroot/video/FileCode");
                    model.fileCode = null;
                    _gFileCourse.Update(model);
                    return Redirect("/panel/ListVideocourse/" + model.IdC);

                }
            }

            return Redirect("/panel");
        }



        [permissionChecker(1)]
        [Route("panel/Deletevideocourse/{id}")]
        public IActionResult Deletevideocourse(int id)
        {
            var model = _gFileCourse.GetById(id);
            if (model != null)
            {

                Delete.DeleteFile(model.file, "wwwroot/video/Course");

                _gFileCourse.Delete(model.IdFC);

            }
            return Redirect("/panel/ListVideocourse/" + model.IdC);
        }


        #endregion
        #region filedownload

        [Route("panel/ListFileDownloadUser")]
        public IActionResult ListFileDownloadUser(int pageid = 1)
        {
            return View(_IFileDownload.GetFileDownloaduseUser(pageid, 7, User.Identity.Name));
        }


        [permissionChecker(1)]
        [ActionName("ListFileDownload")]
        [Route("panel/ListFileDownload")]
        public IActionResult ListFileDownload(int pageid = 1, string filtertitel = null, string tag = null)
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
            ViewBag.filtertitel = filtertitel;
            ViewBag.tag = tag;
            return View(_IFileDownload.GetAllFileDownload(pageid, filtertitel, tag, 7, User.Identity.Name));
        }


        [permissionChecker(1)]
        [Route("panel/creatFileDownload")]
        public IActionResult creatFileDownload()
        {
            return View();
        }

        [permissionChecker(1)]
        [Route("panel/creatFileDownload")]
        [HttpPost]
        public IActionResult creatFileDownload(FileDownload model, IFormFile? fileD, IFormFile? imgF)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }
                if (fileD == null || imgF == null)
                {
                    return View(model);
                }
                model.Description = model.Description.SA();
                if (fileD != null)
                {
                    var file = Save.SaveFile(fileD, "wwwroot/FileDownload/File", model.name);
                    model.file = file.Item2;
                }
                if (imgF != null)
                {

                    var image = SaveImage.SaveImageNews(imgF, "wwwroot/Img/FileDownload/Org");
                    convertorimage.Image_resize("wwwroot/Img/FileDownload/Org/" + image.Item2, "wwwroot/Img/FileDownload/thum/" + image.Item2, 500);
                    model.img = image.Item2;
                }
                var key = ShortLink.Make(4);
                while (_IFileDownload.IsShortKey(key))
                {
                    key = ShortLink.Make(4);
                }
                model.ShortKey = key;
                _gFileDownload.Insert(model);
                TempData["Notification"] = $"فایل {model.name} با موفقیت ثبت شد";
                return RedirectToAction("ListFileDownload");
            }
            catch (Exception)
            {

                TempData["Notification"] = $"مشکل در ثبت فایل";
                return RedirectToAction("ListFileDownload");
            }
        }
        [permissionChecker(1)]
        [Route("panel/UpdateFileDownload/{id?}")]
        public IActionResult UpdateFileDownload(int id)
        {
            var t = _gFileDownload.GetById(id);
            return View(t);
        }

        [permissionChecker(1)]
        [Route("panel/UpdateFileDownload/{id?}")]
        [HttpPost]
        public IActionResult UpdateFileDownload(FileDownload model, IFormFile? fileD, IFormFile? img)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            model.Description = model.Description.SA();

            if (fileD != null)
            {
                if (IsExist.ExistFile(model.file, "wwwroot/FileDownload/File"))
                {
                    Delete.DeleteFile(model.file, "wwwroot/FileDownload/File");
                }
                var file = Save.SaveFile(fileD, "wwwroot/FileDownload/File", model.name);
                model.file = file.Item2;
            }
            if (img != null)
            {
                var image = SaveImage.SaveImageNews(img, "wwwroot/Img/FileDownload/Org");
                convertorimage.Image_resize("wwwroot/Img/FileDownload/Org/" + image.Item2, "wwwroot/Img/FileDownload/thum/" + image.Item2, 500);
                DeleteImage.Deleteimage(model.img, "wwwroot/Img/FileDownload/Org");
                DeleteImage.Deleteimage(model.img, "wwwroot/Img/FileDownload/thum");
                model.img = image.Item2;
            }

            _gFileDownload.Update(model);
            TempData["Notification"] = $"فایل {model.name} با موفقیت ویرایش شد";
            return RedirectToAction("ListFileDownload");
        }
        [permissionChecker(1)]
        [Route("panel/DeleteFileDownload/{id}")]
        public IActionResult DeleteFileDownload(int id)
        {
            var model = _gFileDownload.GetById(id);
            if (model != null)
            {
                if (IsExist.ExistFile(model.img, "wwwroot/Img/FileDownload/Org"))
                {
                    DeleteImage.Deleteimage(model.img, "wwwroot/Img/FileDownload/Org");

                }
                if (IsExist.ExistFile(model.img, "wwwroot/Img/FileDownload/thum"))
                {
                    DeleteImage.Deleteimage(model.img, "wwwroot/Img/FileDownload/thum");
                }
                if (IsExist.ExistFile(model.file, "wwwroot/FileDownload/File"))
                {
                    Delete.DeleteFile(model.file, "wwwroot/FileDownload/File");
                }
                _gFileDownload.Delete(model.Id);

            }
            return Redirect("/panel/ListFileDownload");
        }

        #endregion

        #region Wallet

        [permissionChecker(4)]
        [Route("panel/AddmonyWalletAdmin")]
        public async Task<IActionResult> AddmonyWalletAdmin(string idcode)
        {
            ViewBag.idcode = idcode;
            return View();
        }

        [permissionChecker(4)]
        [Route("panel/AddmonyWalletAdmin")]
        [HttpPost]
        public async Task<IActionResult> AddmonyWalletAdmin(ChargeWalletByAdminViewMode model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            string Description = $"  شارژکیف پول توسط  {_User.FindUser(User.Identity.Name).FullName} ";
            var idwallet = _User.AddWallet(model.Amount, true, model.codeiduser, Description, "", 1);
            TempData["Notification"] = $"کیف پول {_User.FindUser(model.codeiduser).FullName} با موفقیت شارژ شد";
            return RedirectToAction("listuser");
        }



        [Route("panel/Factor/{id}")]
        public async Task<IActionResult> Factor(int id)
        {

            return View(_gwallet.GetById(id));
        }

        [Route("panel/Wallet")]
        public async Task<IActionResult> Wallet(int pageid = 1)
        {
            ViewBag.wallet = await _User.GetListWallet(User.Identity.Name, pageid, 10);
            return View();
        }

        [Route("panel/ChargeWallet")]
        [HttpPost]
        public async Task<IActionResult> ChargeWallet(ChargeWalletViewMode model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            string Description = $"  شارژکیف پول {_User.FindUser(User.Identity.Name).FullName}";
            var idwallet = _User.AddWallet(model.Amount, false, User.Identity.Name, Description, "", 1,"","","شارژ-");
            IPGDataModel ipgdata = new IPGDataModel();
            ipgdata.Amount = long.Parse(model.Amount.ToString());
            ipgdata.IDWallet = await idwallet;
            string serializedData = Newtonsoft.Json.JsonConvert.SerializeObject(ipgdata);
            TempData[User.Identity.Name] = serializedData;
            return RedirectToAction("Index", "Payment");
            //var payment = new ZarinpalSandbox.Payment(model.Amount);
            ////var res = payment.PaymentRequest($"  شارژکیف پول {_User.FindUser(User.Identity.Name).FullName}", $"https://localhost:44306/PaymentFactorZarinpal/{idwallet}", _User.FindUser(User.Identity.Name).Email, _User.FindUser(User.Identity.Name).Mobile);
            //var res = payment.PaymentRequest($"  شارژکیف پول {_User.FindUser(User.Identity.Name).FullName}", $"http://geolearnr.ir/PaymentFactorZarinpal/{idwallet}", _User.FindUser(User.Identity.Name).Email, _User.FindUser(User.Identity.Name).Mobile);

            //if (res.Result.Status == 100)
            //{
            //    return Redirect("https://sandbox.zarinpal.com/pg/StartPay/" + res.Result.Authority);
            //}
            //else
            //{
            //    return BadRequest();
            //}

            return Redirect("/panel/Wallet");
        }
        [Route("PaymentFactorZarinpal/{idwallet}/{id?}")]
        public IActionResult PaymentFactorZarinpal(int idwallet, int id)
        {
            var d = HttpContext.Request.Query["Status"];
            if (HttpContext.Request.Query["Status"] != "" && HttpContext.Request.Query["Status"].ToString().ToLower() == "ok" &&
                HttpContext.Request.Query["Authority"] != "")

            {
                var authority = HttpContext.Request.Query["Authority"].ToString();
                var Wallet = _gwallet.GetById(idwallet);
                var payment = new ZarinpalSandbox.Payment(Wallet.Amount);
                var resualt = payment.Verification(authority).Result;
                if (resualt.Status == 100)
                {
                    Wallet.IsPay = true;
                    Wallet.RefId = (resualt.RefId).ToString();
                    _gwallet.Update(Wallet);

                    if (id == 1)//ثبت گروهی دوره و خرید مستقیم از درگاه
                    {
                        _User.AddWallet(Wallet.Amount, true, User.Identity.Name, " برداشت", Wallet.CourseId, TypeId: 2);
                        foreach (var item in SpelitTag.tag(Wallet.CourseId))
                        {
                            if (item != "")
                            {
                                _Course.AddCoursUser(User.Identity.Name, int.Parse(item));
                            }
                        }

                    }
                    ViewBag.refid = resualt.RefId;

                }
                else
                {
                    ViewBag.refid = null;
                }

            }
            return View();

        }

        #endregion

        #region news
        [permissionChecker(2)]
        [ActionName("ListNews")]
        [Route("panel/ListNews")]
        public IActionResult ListNews(List<string> checkdelete, int pageid = 1, string filtertitel = null, string tag = null)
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
            if (checkdelete.Count() != 0)
            {
                //_news.DeleteL(checkdelete);
            }
            ViewBag.filtertitel = filtertitel;
            ViewBag.tag = tag;
            return View(_news.GetAllNews(pageid, filtertitel, tag, 10, false, User.Identity.Name));
        }
        [permissionChecker(2)]
        [Route("panel/CommentNews/{id?}")]
        public IActionResult CommentNews(int id, int pageid = 1)
        {
            ViewBag.idnews = id;
            return View(_news.GetAllNewsComment(id, pageid));
        }
        [permissionChecker(2)]
        [Route("panel/AnswercommentNews/{idcomment?}")]
        public IActionResult AnswercommentNews(int idcomment)
        {
            //visit
            var comment = _gNewsComment.GetById(idcomment);
            comment.User = _gUser.GetById(comment.idU);
            comment.IsVisit = true;
            _gNewsComment.Update(comment);
            return View(comment);
        }
        [permissionChecker(1)]
        [Route("panel/DeletecommentNews/{idcomment?}")]
        public IActionResult DeletecommentNews(int idcomment)
        {
            //visit

            var comment = _gNewsComment.GetById(idcomment);
            var listparentcommentNews = _news.GetParentNewsComment(idcomment);
            if (listparentcommentNews.Count != 0)
            {
                foreach (var item in listparentcommentNews)
                {
                    _gNewsComment.Delete(item.Id);
                }
            }

            _gNewsComment.Delete(comment);
            return Redirect($"/panel/CommentNews?id={comment.idC}");
        }
        [Route("addcommentNewsAnswer")]
        [HttpPost]
        public IActionResult addcommentNewsAnswer(string userid = null, int Parentid = 0, string Newsid = null, string CMText = "")
        {
            var comment = _gNewsComment.GetById(Parentid);
            if (comment != null)
            {
                comment.IsVisit = true;
                comment.IsAllow = true;
                _gNewsComment.Update(comment);
            }
            CMText = CMText.SA();
            NewsComment CM = new NewsComment
            {
                comment = CMText,
                IsAllow = true,
                Date = DateTime.Now,
                idC = int.Parse(Newsid),
                idU = int.Parse(userid),
                Parentid = Parentid

            };
            _gNewsComment.Insert(CM);

            return Redirect("/panel/CommentNews/?id=" + Newsid);
        }
        [permissionChecker(2)]
        [Route("panel/DeleteNews/{id}")]
        public IActionResult DeleteNews(int id)
        {
            if (_news.GetImageNews(id).Count != 0)
            {
                foreach (var item in _news.GetImageNews(id))
                {
                    DeleteImage.Deleteimage(_news.FindImageNews(item.Id).PathFile, "wwwroot/Img/News/Org");
                    DeleteImage.Deleteimage(_news.FindImageNews(item.Id).PathFile, "wwwroot/Img/News/thum");

                    _gFileNews.Delete(item.Id);

                }
            }


            _gNews.Delete(id);
            return Redirect("/panel/ListNews");
        }

        [permissionChecker(2)]
        [Route("panel/DetailImageNews/{id}")]
        public IActionResult DetailImageNews(int id)
        {
            ViewBag.ID = id;

            if (_news.NewsIsImage(id))
            {
                ViewBag.IsImageNews = true;
                return View(_news.GetImageNews(id));
            }
            return Redirect("/panel/ListNews");
        }

        [permissionChecker(2)]
        [Route("panel/DetailImageNews/{id}")]
        [HttpPost]
        public IActionResult DetailImageNews(List<FileNews> fileNews, string? SelectFirst, List<int>? CheckDelete, int id)
        {
            if (!string.IsNullOrEmpty(SelectFirst))
            {
                _news.SetFirstImage(int.Parse(SelectFirst), id);
                return Redirect("/panel/DetailImageNews/{id}");
            }
            if (CheckDelete.Count() != 0)
            {
                foreach (var item in CheckDelete)
                {
                    DeleteImage.Deleteimage(_news.FindImageNews(item).PathFile, "wwwroot/Img/News/Org");
                    DeleteImage.Deleteimage(_news.FindImageNews(item).PathFile, "wwwroot/Img/News/thum");
                    _gFileNews.DeleteWhitList(CheckDelete);
                }
                if (!ModelState.IsValid == true)
                {
                    return View(fileNews);
                }
                // to do change filenews
            }
            return Redirect("/panel/ListNews");
        }

        [permissionChecker(2)]
        [Route("panel/CreatImageNews/{id}")]
        public IActionResult CreatImageNews(int id)
        {
            return View();
        }

        [permissionChecker(2)]
        [Route("panel/CreatImageNews/{id}")]
        [HttpPost]
        public IActionResult CreatImageNews(FileNewsViewModel file, int id)
        {
            if (!ModelState.IsValid)
            {
                return View(file);
            }
            foreach (var item in file.files)
            {
                var image = SaveImage.SaveImageNews(item, "wwwroot/Img/News/Org");
                convertorimage.Image_resize("wwwroot/Img/News/Org/" + image.Item2, "wwwroot/Img/News/thum/" + image.Item2, 500);
                FileNews fileNews = new FileNews()
                {
                    IdN = id,
                    PathFile = image.Item2,
                    IsFirst = true
                };

                _gFileNews.Insert(fileNews);
            }
            return Redirect("/panel/DetailImageNews/{id}");
        }

        [permissionChecker(2)]
        [Route("panel/CreatNews")]
        public IActionResult CreatNews()
        {
            RefreshMenu();
            return View();
        }

        [permissionChecker(2)]
        [Route("panel/CreatNews")]
        [HttpPost]
        public async Task<IActionResult> CreatNews(News model, bool chk1)
        {
            RefreshMenu();
            model.CountView = 0;
            model.IsSearch = false;
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var key = ShortLink.Make(4);
            while (_news.IsShortKey(key))
            {
                key = ShortLink.Make(4);
            }
            model.ShortKey = key;
            _gNews.Insert(model);

            NewsEmail Email = new NewsEmail()
            {
                author = model.author,
                Date = model.DetaNews,
                ShortKey = _gNews.GetById(model.IdNews).ShortKey,
                TitelN = _gNews.GetById(model.IdNews).TitelNews,
            };
            var Body = _renderService.RenderToStringAsync("_EmailNews", Email);

            foreach (var item in await _news.GetAllEmailSendNews())
            {
                await SendEmail.Send( item.Email, $"مقاله{_gNews.GetById(model.IdNews).TitelNews}", Body);

            }
            TempData["Notification"] = $"مقاله {model.FileName} با موفقیت ثبت شد";
            return RedirectToAction("ListNews");
        }

        [permissionChecker(2)]
        [Route("panel/UpdateNews/{id?}")]
        public IActionResult UpdateNews(int id)
        {

            var News = _gNews.GetById(id);
            return View(News);
        }

        [permissionChecker(2)]
        [Route("panel/UpdateNews/{id?}")]
        [HttpPost]
        public IActionResult UpdateNews(News model)
        {
            //if (!ModelState.IsValid)
            //{
            //    return View(model);
            //}
            if (model.ShortKey == null)
            {
                var key = ShortLink.Make(4);
                while (_news.IsShortKey(key))
                {
                    key = ShortLink.Make(4);
                }
                model.ShortKey = key;
            }

            model.IsSearch = false;
            _gNews.Update(model);
            TempData["Notification"] = $"مقاله {model.FileName} با موفقیت ویرایش شد";
            return RedirectToAction("ListNews");
        }
        #endregion

        #region slider

        [permissionChecker(8)]
        [ActionName("ListSlider")]
        [Route("panel/ListSlider")]
        public IActionResult ListSlider(List<string> checkdelete, int pageid = 1, string filtertitel = null)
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
            if (checkdelete.Count() != 0)
            {
                //_news.DeleteL(checkdelete);
            }
            ViewBag.filtertitel = filtertitel;
            var t = _Slider.GetAllSlider(pageid, filtertitel, 4);
            return View(_Slider.GetAllSlider(pageid, filtertitel, 4));
        }

        [permissionChecker(8)]
        [Route("panel/CreatSlider")]
        public IActionResult CreatSlider()
        {

            return View();
        }

        [permissionChecker(8)]
        [Route("panel/CreatSlider")]
        [HttpPost]
        public IActionResult CreatSlider(SliderViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return View(model);
            }
            model.slider.DetaSlider = DateTime.Now;
            var image = SaveImage.SaveImageNews(model.fileimage, "wwwroot/Img/Slider/Org");
            convertorimage.Image_resize("wwwroot/Img/Slider/Org/" + image.Item2, "wwwroot/Img/Slider/thum/" + image.Item2, 500);
            model.slider.FileName = image.Item2;
            _gSlider.Insert(model.slider);
            TempData["Notification"] = $"اسلایدر {model.slider.FileName} با موفقیت ثبت شد";
            return RedirectToAction("ListSlider");
        }

        [permissionChecker(8)]
        [Route("panel/UpdateSlider/{id?}")]
        public IActionResult UpdateSlider(int id)
        {
            SliderViewModel model = new SliderViewModel()
            {
                fileimage = null,
                slider = _gSlider.GetEntity(p => p.Id == id)
            };
            return View(model);
        }

        [permissionChecker(8)]
        [Route("panel/UpdateSlider/{id?}")]
        [HttpPost]
        public IActionResult UpdateSlider(SliderViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return View(model);
            }
            model.slider.DetaSlider = DateTime.Now;
            if (model.fileimage != null)
            {
                DeleteImage.Deleteimage(model.slider.FileName, "wwwroot/Img/Slider/Org");
                DeleteImage.Deleteimage(model.slider.FileName, "wwwroot/Img/Slider/thum");
                var image = SaveImage.SaveImageNews(model.fileimage, "wwwroot/Img/Slider/Org");
                convertorimage.Image_resize("wwwroot/Img/Slider/Org/" + image.Item2, "wwwroot/Img/Slider/thum/" + image.Item2, 500);
                model.slider.FileName = image.Item2;

            }
            _gSlider.Update(model.slider);
            TempData["Notification"] = $"اسلایدر {model.slider.FileName} با موفقیت ویرایش شد";
            return RedirectToAction("ListSlider");
        }

        [permissionChecker(8)]
        [Route("panel/DeleteSlider/{id}")]
        public IActionResult DeleteSlider(int id)
        {
            var slider = _gSlider.GetById(id);
            DeleteImage.Deleteimage(slider.FileName, "wwwroot/Img/Slider/Org");
            DeleteImage.Deleteimage(slider.FileName, "wwwroot/Img/Slider/thum");
            _gSlider.Delete(id);
            return Redirect("/panel/ListSlider");
        }
        #endregion

        #region DisCount
        [permissionChecker(5)]
        [ActionName("ListDisCount")]
        [Route("panel/ListDisCount")]
        public IActionResult ListDisCount(int pageid = 1, string filtertitel = null)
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
            ViewBag.filtertitel = filtertitel;
            return View(_Discount.GetAllDiscount(pageid, filtertitel, 8, ""));

        }
        [permissionChecker(5)]
        [Route("panel/creatDiscount")]
        public IActionResult creatDiscount()
        {
            return View();

        }

        [permissionChecker(5)]
        [Route("panel/creatDiscount")]
        [HttpPost]
        public IActionResult creatDiscount(DisCount model, string stDate = "", string edDate = "")
        {
            if (stDate != "")
            {
                string[] std = stDate.Split('/');
                model.StartDiscount = new DateTime(int.Parse(std[0]),
                    int.Parse(std[1]),
                    int.Parse(std[2]),
                    new PersianCalendar()
                    );
            }

            if (edDate != "")
            {
                string[] edd = edDate.Split('/');
                model.EndDiscount = new DateTime(int.Parse(edd[0]),
                    int.Parse(edd[1]),
                    int.Parse(edd[2]),
                    new PersianCalendar()
                );
            }


            if (!ModelState.IsValid)
            {
                return View(model);
            }
            _gDisCount.Insert(model);
            TempData["Notification"] = $"کد تخفیف {model.TitelDiscount} با موفقیت ثبت شد";
            return RedirectToAction("ListDisCount");

        }

        [permissionChecker(5)]
        [Route("panel/UpdateDiscount/{id?}")]
        public IActionResult UpdateDiscount(int id)
        {
            return View(_gDisCount.GetById(id));

        }

        [permissionChecker(5)]
        [Route("panel/UpdateDiscount/{id?}")]
        [HttpPost]
        public IActionResult UpdateDiscount(DisCount model, string stDate = "", string edDate = "")
        {
            if (stDate != "")
            {
                string[] std = stDate.Split('/');
                model.StartDiscount = new DateTime(int.Parse(std[0]),
                    int.Parse(std[1]),
                    int.Parse(std[2]),
                    new PersianCalendar()
                    );
            }

            if (edDate != "")
            {
                string[] edd = edDate.Split('/');
                model.EndDiscount = new DateTime(int.Parse(edd[0]),
                    int.Parse(edd[1]),
                    int.Parse(edd[2]),
                    new PersianCalendar()
                );
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            _gDisCount.Update(model);
            TempData["Notification"] = $"کد تخفیف {model.TitelDiscount} با موفقیت ویرایش شد";
            return RedirectToAction("ListDisCount");

        }

        [permissionChecker(5)]
        [Route("panel/DeleteDiscount/{id}")]
        public IActionResult DeleteDiscount(int id)
        {
            var model = _gDisCount.GetById(id);
            if (model != null)
            {
                _gDisCount.Delete(model.IdDiscount);
            }
            return Redirect("/panel/ListDisCount");
        }

        #endregion

        #region page
        [permissionChecker(7)]
        [ActionName("ListPage")]

        public IActionResult ListPage(List<string> checkdelete, int pageid = 1, string filtertitel = null, string tag = null)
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
            if (checkdelete.Count() != 0)
            {
                //_news.DeleteL(checkdelete);
            }
            ViewBag.filtertitel = filtertitel;
            ViewBag.tag = tag;
            return View(_Page.GetAllPage(pageid, filtertitel, tag, 8));
        }
        [permissionChecker(7)]
        [Route("panel/DeletePage/{id}")]
        public IActionResult DeletePage(int id)
        {
            if (_Page.GetImagePage(id).Count != 0)
            {
                foreach (var item in _Page.GetImagePage(id))
                {
                    DeleteImage.Deleteimage(_Page.FindImagePage(item.Id).PathFile, "wwwroot/Img/Page/Org");
                    DeleteImage.Deleteimage(_Page.FindImagePage(item.Id).PathFile, "wwwroot/Img/Page/thum");

                    _gFilePage.Delete(item.Id);

                }
            }


            _gPage.Delete(id);
            return Redirect("/panel/ListPage");
        }


        [permissionChecker(7)]
        [Route("Panel/CreatPage")]
        public IActionResult CreatPage()
        {

            return View();
        }

        [permissionChecker(7)]
        [Route("Panel/CreatPage")]
        [HttpPost]
        public IActionResult CreatPage(Data.TMU.Model.Page.Page page)
        {
            if (!ModelState.IsValid)
            {
                return View(page);
            }
            _gPage.Insert(page);
            TempData["Notification"] = $"صفحه {page.TitelPage} با موفقیت ثبت شد";
            return RedirectToAction("ListPage");
        }


        [permissionChecker(7)]
        [Route("panel/UpdatePage/{id?}")]
        public IActionResult UpdatePage(int id)
        {
            return View(_gPage.GetById(id));
        }

        [permissionChecker(7)]
        [Route("panel/UpdatePage/{id?}")]
        [HttpPost]
        public IActionResult UpdatePage(Data.TMU.Model.Page.Page model)
        {


            //if (!ModelState.IsValid)
            //{
            //    return View(model);
            //}
            _gPage.Update(model);
            TempData["Notification"] = $"صفحه {model.TitelPage} با موفقیت ویرایش شد";
            return RedirectToAction("ListPage");
        }


        //[permissionChecker(7)]
        //[permissionChecker(1003)]
        //[Route("panel/DetailImagePage/{id}")]
        //public IActionResult DetailImagePage(int id)
        //{
        //    ViewBag.ID = id;

        //    if (_Page.PageIsImage(id))
        //    {
        //        ViewBag.IsImagePage = true;
        //        return View(_Page.GetImagePage(id));
        //    }
        //    return Redirect("/panel/ListPage");
        //}

        //[permissionChecker(7)]
        //[Route("panel/DetailImagePage/{id}")]
        //[HttpPost]
        //public IActionResult DetailImagePage(List<FilePage> filePage, string? SelectFirst, List<int>? CheckDelete, int id)
        //{
        //    if (!string.IsNullOrEmpty(SelectFirst))
        //    {
        //        _Page.SetFirstImage(int.Parse(SelectFirst), id);
        //        return Redirect("/panel/DetailImagePage/{id}");
        //    }
        //    if (CheckDelete.Count() != 0)
        //    {
        //        foreach (var item in CheckDelete)
        //        {
        //            DeleteImage.Deleteimage(_Page.FindImagePage(item).PathFile, "wwwroot/Img/Page/Org");
        //            DeleteImage.Deleteimage(_Page.FindImagePage(item).PathFile, "wwwroot/Img/Page/thum");
        //            _gFilePage.DeleteWhitList(CheckDelete);
        //        }
        //        if (!ModelState.IsValid == true)
        //        {
        //            return View(filePage);
        //        }
        //        // to do change filenews
        //    }
        //    return Redirect("/panel/ListPage");
        //}

        //[permissionChecker(7)]
        //[Route("panel/CreatImagePage/{id}")]
        //public IActionResult CreatImagePage(int id)
        //{
        //    return View();
        //}

        //[permissionChecker(7)]
        //[Route("panel/CreatImagePage/{id}")]
        //[HttpPost]
        //public IActionResult CreatImagePage(FilePageViewModel file, int id)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return View(file);
        //    }
        //    foreach (var item in file.files)
        //    {
        //        var image = SaveImage.SaveImageNews(item, "wwwroot/Img/Page/Org");
        //        convertorimage.Image_resize("wwwroot/Img/Page/Org/" + image.Item2, "wwwroot/Img/Page/thum/" + image.Item2, 500);
        //        FilePage filePage = new FilePage()
        //        {
        //            IdP = id,
        //            PathFile = image.Item2
        //        };
        //        _gFilePage.Insert(filePage);
        //    }
        //    return Redirect("/panel/DetailImagePage/{id}");
        //}


        //[permissionChecker(7)]
        //[Route("panel/InsertImagePage")]
        //public IActionResult InsertImagePage()
        //{
        //    return View();
        //}
        //[permissionChecker(7)]
        //[Route("panel/InsertImagePage")]
        //[HttpPost]
        //public IActionResult InsertImagePage(ImagePageViewModel file)
        //{
        //    //if (!ModelState.IsValid)
        //    //{
        //    //    return View(file);
        //    //}
        //    foreach (var item in file.files)
        //    {
        //        var image = SaveImage.SaveImageNews(item, "wwwroot/Img/ImageSite/Org");
        //        convertorimage.Image_resize("wwwroot/Img/ImageSite/Org/" + image.Item2, "wwwroot/Img/ImageSite/thum/" + image.Item2, 500);
        //        file.ImagePage.PathFile = image.Item2;
        //        _gImagePage.Insert(file.ImagePage);
        //    }
        //    return Redirect("/panel/ShowImagePage");
        //}


        //[permissionChecker(7)]
        //[Route("panel/ShowImagePage")]
        //public IActionResult ShowImagePage(int pageid = 1, string filtertitel = null, string tag = null)
        //{
        //    return View(_Page.GetAllImagePage(pageid, filtertitel, tag, 12));
        //}
        //[permissionChecker(7)]
        //[Route("panel/DeleteImagePage")]
        //[HttpPost]
        //public IActionResult DeleteImagePage(List<FilePage> filePage, List<int>? CheckDelete)
        //{
        //    //if (!string.IsNullOrEmpty(SelectFirst))
        //    //{
        //    //    _Page.SetFirstImage(int.Parse(SelectFirst), id);
        //    //    return Redirect("/panel/DetailImagePage/{id}");
        //    //}
        //    if (CheckDelete.Count() != 0)
        //    {
        //        foreach (var item in CheckDelete)
        //        {
        //            DeleteImage.Deleteimage(_Page.FindImageSite(item).PathFile, "wwwroot/Img/ImageSite/Org");
        //            DeleteImage.Deleteimage(_Page.FindImageSite(item).PathFile, "wwwroot/Img/ImageSite/thum");
        //            _gImagePage.DeleteWhitList(CheckDelete);
        //        }
        //        //if (!ModelState.IsValid == true)
        //        //{
        //        //    return View(filePage);
        //        //}
        //        // to do change filenews
        //    }
        //    return Redirect("/panel/ShowImagePage");
        //}

        #endregion

        #region navbar

        [permissionChecker(3)]
        [ActionName("ListNavbar")]
        [Route("panel/ListNavbar/{filtertitel?}")]
        public IActionResult ListNavbar(List<string> checkdelete, int pageid = 1, string filtertitel = null)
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
            if (checkdelete.Count() != 0)
            {
                //_news.DeleteL(checkdelete);
            }
            ViewBag.filtertitel = filtertitel;
            return View(_Navbar.GetAllNavbar(pageid, filtertitel, 10, "خبری"));
        }

        [permissionChecker(3)]
        [Route("/panel/CreatNavbar")]
        public IActionResult CreatNav()
        {
            RefreshNavbar();
            return View();
        }

        [permissionChecker(3)]
        [Route("/panel/CreatNavbar")]
        [HttpPost]
        public IActionResult CreatNav(Navbar nav, bool chk1, bool chk2, string? ParentId2)
        {
            if (!ModelState.IsValid)
            {
                return View(nav);
            }
            if (chk1 == false)
            {
                nav.ParentId = 0;
            }
            if (chk1 && chk2 && nav.Id != int.Parse(ParentId2))
            {
                nav.ParentId = int.Parse(ParentId2);
            }


            _gNavbar.Insert(nav);
            TempData["Notification"] = $"منو {nav.TitelNav} با موفقیت ثبت شد";
            return RedirectToAction("ListNavbar");
        }
        [permissionChecker(3)]
        [Route("/panel/UpdateNavbar/{id?}")]
        public IActionResult UpdateNavbar(int id)
        {
            RefreshNavbar();
            if (id != 0)
            {
                return View(_gNavbar.GetById(id));
            }
            else
            {
                return Redirect("/Panel/ListNavbar");
            }
        }


        [permissionChecker(3)]
        [Route("/panel/UpdateNavbar/{id?}")]
        [HttpPost]
        public IActionResult UpdateNavbar(Navbar nav, bool chk1)
        {
            if (!ModelState.IsValid)
            {
                return View(nav);
            }
            if (chk1 == false && !_Navbar.IsParent(nav.Id))
            {
                nav.ParentId = 0;
            }
            _gNavbar.Update(nav);
            TempData["Notification"] = $"منو {nav.TitelNav} با موفقیت ویرایش شد";
            return RedirectToAction("ListNavbar");
        }

        [permissionChecker(3)]
        [Route("/panel/DeleteNavbar/{id?}")]
        public IActionResult DeleteNavbar(int id)
        {
            if (id != 0 && !_Navbar.IsParent(id))
            {
                _gNavbar.Delete(id);

            }
            return Redirect("/Panel/ListNavbar");
        }

        #endregion

        #region menu
        [permissionChecker(3)]
        [Route("panel/Menu")]
        public IActionResult AddMenu()
        {
            RefreshMenu();
            return View();
        }
        [permissionChecker(3)]
        [Route("panel/Menu")]
        [HttpPost]
        public IActionResult AddMenu(Menu menu, string? ParentId2, bool chk1, bool chk2)
        {
            RefreshMenu();
            if (!ModelState.IsValid)
            {
                return View(menu);
            }
            if (chk1 == false)
            {
                menu.ParentId = 0;
            }
            if (!string.IsNullOrEmpty(ParentId2) && chk2 == true && chk1 == true)
            {
                menu.ParentId = int.Parse(ParentId2);
            }
            _gMenu.Insert(menu);

            return Redirect("/panel/ListMenu");
        }

        [permissionChecker(3)]
        [Route("panel/UpdateMenu/{id}")]
        public IActionResult UpdateMenu(int id)
        {
            RefreshMenu();
            ViewBag.id = id;
            var f = _gMenu.GetById(id);
            ViewBag.infoMenu = f;
            return View(f);
        }

        [permissionChecker(3)]
        [Route("panel/UpdateMenu/{id}")]
        [HttpPost]
        public IActionResult UpdateMenu(Menu menu, string? ParentId2, bool chk1, bool chk2)
        {
            RefreshMenu();
            if (!ModelState.IsValid)
            {
                return View(menu);
            }
            //if (chk1 == false)
            //{
            //    menu.ParentId = 0;
            //}
            //if (!string.IsNullOrEmpty(ParentId2) && chk2 == true && chk1 == true)
            //{
            //    menu.ParentId = int.Parse(ParentId2);
            //}
            _gMenu.Update(menu);

            return Redirect("/panel/ListMenu");
        }

        [permissionChecker(3)]
        [Route("panel/ListMenu/{filtertitel?}")]
        public IActionResult ListMenu(List<string> checkdelete, int pageid = 1, string filtertitel = null)
        {

            if (checkdelete.Count() != 0)
            {
                //_news.DeleteL(checkdelete);
            }
            ViewBag.filtertitel = filtertitel;
            return View(_Menu.GetAllMenu(pageid, filtertitel, 7));
        }

        [permissionChecker(3)]
        [Route("panel/DeleteMenu/{id}")]
        public IActionResult DeleteMenu(int id)
        {
            if (_gMenu.GetById(id) != null)
            {
                _gMenu.Delete(id);
            }
            return View("/Panel/ListMenu");
        }
        #endregion

        #region ImageServer

        [Route("panel/ListImageServer")]
        public IActionResult ListImageServer(int pageid = 1, string filtertitel = null)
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
            return View(_iimageS.GetAllUserImageS(1, filtertitel, User.Identity.Name, 20));
        }

        [Route("panel/CreatImageServer")]
        public IActionResult CreatImageServer()
        {
            return View();
        }

        [Route("panel/CreatImageServer")]
        [HttpPost]
        public IActionResult CreatImageServer(ImageServer model, IFormFile? fileimg)
        {
            if (fileimg == null)
            {
                return View(model);
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (fileimg != null)
            {

                var image = SaveImage.SaveImageNews(fileimg, "wwwroot/Img/imageserver/Org");
                convertorimage.Image_resize("wwwroot/Img/imageserver/Org/" + image.Item2, "wwwroot/Img/imageserver/thum/" + image.Item2, 500);
                model.FileName = image.Item2;
            }
            var key = model.ShortLink;
            while (_iimageS.IsShortKey(key))
            {
                key = ShortLink.Make(4);
            }
            model.ShortLink = key;
            _gimageS.Insert(model);
            TempData["Notification"] = $"عکس {model.titel} با موفقیت ثبت شد";
            return RedirectToAction("ListImageServer");
        }

        [Route("panel/DeleteListImageServer/{id}")]
        public IActionResult DeleteListImageServer(int id)
        {
            var model = _gimageS.GetById(id);
            if (model != null)
            {
                DeleteImage.Deleteimage(model.FileName, "wwwroot/Img/imageserver/Org");
                DeleteImage.Deleteimage(model.FileName, "wwwroot/Img/imageserver/thum");
                _gimageS.Delete(model.IdIS);

            }
            return Redirect("/panel/ListImageServer");
        }
        #endregion

        [Route("Cart")]
        public IActionResult Cart()
        {

            List<CartShop> cart = new List<CartShop>();
            if (_session.Get("cart") != null)
            {
                cart = JsonSerializer.Deserialize<List<CartShop>>(_session.Get("cart"));
            }
            return View(CalculatorCart(cart));
        }
        public IActionResult DeleteCart(int id)
        {
            string type = "";
            int idtype = id % 10;
            switch (idtype)
            {
                case 1:
                    type = "course";
                    break;
                case 2:
                    type = "FD";
                    break;
            }
            id = id / 10;
            List<CartShop> cart = new List<CartShop>();
            if (_session.Get("cart") != null)
            {
                cart = JsonSerializer.Deserialize<List<CartShop>>(_session.Get("cart"));
                int indexof = cart.FindIndex(p => p.id == id && p.Type== type);
                cart.RemoveAt(indexof);
            }
            HttpContext.Session.Set("cart", JsonSerializer.SerializeToUtf8Bytes(cart));
            return Redirect("/Cart");
        }
        [Route("AddCart")]
        public int AddCart(int id)
        {
            
            int idtype = id % 10;
            id = id / 10;
            var Type="";
            var shortkey = "";
            if (idtype==1)
            {
                Type = "course";
                shortkey = _gCourse.GetById(id).ShortKey;
            }
            if (idtype == 2)
            {
                Type = "FD";
                shortkey = _gFileDownload.GetById(id).ShortKey;
            }
            List<CartShop> cart = new List<CartShop>();
            if (_session.Get("cart") != null)
            {
                cart = JsonSerializer.Deserialize<List<CartShop>>(_session.Get("cart"));
            }
            if (cart.Any(p => p.shortkey == shortkey))
            {
                int indexof = cart.FindIndex(p => p.shortkey == shortkey);
                //cart[indexof].Count++;

            }
            else
            {
                switch (Type)
                {
                    case "course":
                        cart.Add(new CartShop()
                        {
                            Count = 1,
                            shortkey = shortkey,
                            Type = Type,
                            id=_gCourse.GetEntity(p=>p.ShortKey==shortkey).Id

                        });
                        break;
                    case "FD":
                        cart.Add(new CartShop()
                        {
                            Count = 1,
                            shortkey = shortkey,
                            Type = Type,
                            id = _gFileDownload.GetEntity(p => p.ShortKey == shortkey).Id
                        });
                        break;
                }


            }
            HttpContext.Session.Set("cart", JsonSerializer.SerializeToUtf8Bytes(cart));
            return cart.Sum(p => p.Count);
        }
        [Route("ShopCount")]
        public int ShopCount()
        {
            List<CartShop> cart = new List<CartShop>();
            if (_session.Get("cart") != null)
            {
                cart = JsonSerializer.Deserialize<List<CartShop>>(_session.Get("cart"));
            }
            HttpContext.Session.Set("cart", JsonSerializer.SerializeToUtf8Bytes(cart));
            return cart.Sum(p => p.Count);

        }

        public ShowCartshopViewModel CalculatorCart(List<Data.TMU.Model.Course.CartShop> Model)
        {

            List<ShowCartShop> ShowCartShop = new List<ShowCartShop>();
            double totalprice = 0;
            var Allpricecource = "";
            var Shortkey = "";
            var offdiscount = "";
            var type = "";
            foreach (var item in Model)
            {
                switch (item.Type)
                {
                    case "course":
                        if (_discount.IsActiveDiscountForCourse(_gCourse.GetById(item.id).ShortKey).Item1)
                        {
                            totalprice += _discount.actionsDiscount(float.Parse(_gCourse.GetById(item.id).price), int.Parse(_discount.IsActiveDiscountForCourse(_gCourse.GetById(item.id).ShortKey).Item2.PercentDiscount));
                            Allpricecource += _discount.actionsDiscount(float.Parse(_gCourse.GetById(item.id).price), int.Parse(_discount.IsActiveDiscountForCourse(_gCourse.GetById(item.id).ShortKey).Item2.PercentDiscount)) + "-";
                            offdiscount += _discount.IsActiveDiscountForCourse(_gCourse.GetById(item.id).ShortKey).Item2.PercentDiscount + "-";
                        }
                        else
                        {
                            totalprice += int.Parse(_gCourse.GetById(item.id).price);
                            Allpricecource += int.Parse(_gCourse.GetById(item.id).price) + "-";
                            offdiscount += 0 + "-";

                        }
                        Shortkey += _gCourse.GetById(item.id).ShortKey + "-";
                        type += "course" + "-";
                        var priceoff = "";
                        var totalpriceOne = "";
                        var isdiscount = _discount.IsActiveDiscountForCourse(_gCourse.GetById(item.id).ShortKey);
                        if (isdiscount.Item1)
                        {
                            priceoff = _discount.IsActiveDiscountForCourse(_gCourse.GetById(item.id).ShortKey).Item2.PercentDiscount;
                            totalpriceOne = _discount.actionsDiscount(float.Parse(_gCourse.GetById(item.id).price), int.Parse(_discount.IsActiveDiscountForCourse(_gCourse.GetById(item.id).ShortKey).Item2.PercentDiscount)).ToString("#,0 تومان");
                        }
                        ShowCartShop SC = new ShowCartShop()
                        {
                            shortkey = _gCourse.GetById(item.id).ShortKey,
                            Type = "course",
                            author = _gCourse.GetById(item.id).author,
                            id = item.id,
                            name = _gCourse.GetById(item.id).name,
                            titel = _gCourse.GetById(item.id).Titel,
                            price = _gCourse.GetById(item.id).price,
                            priceoff = priceoff,
                            Totalprice = totalpriceOne,
                            image = "~/Img/course/thum/" + _gCourse.GetById(item.id).img,

                        };
                        ShowCartShop.Add(SC);
                        break;

                    case "FD":
                        totalprice += int.Parse(_gFileDownload.GetById(item.id).price);
                        Allpricecource += int.Parse(_gFileDownload.GetById(item.id).price) + "-";
                        offdiscount += 0 + "-";
                        Shortkey += _gFileDownload.GetById(item.id).ShortKey + "-";
                        type += "FD" + "-";
                        ShowCartShop SCFD = new ShowCartShop()
                        {
                            shortkey = _gFileDownload.GetById(item.id).ShortKey,
                            Type = "FD",
                            author = _gFileDownload.GetById(item.id).author,
                            id = item.id,
                            name = _gFileDownload.GetById(item.id).name,
                            titel = _gFileDownload.GetById(item.id).Titel,
                            price = _gFileDownload.GetById(item.id).price,
                            image = "~/Img/FileDownload/thum/" + _gFileDownload.GetById(item.id).img,
                            priceoff = "0",
                            Totalprice = _discount.actionsDiscount(float.Parse(_gFileDownload.GetById(item.id).price), int.Parse("0")).ToString("#,0 تومان")
                        };
                        ShowCartShop.Add(SCFD);
                        break;

                }

            }

            return new ShowCartshopViewModel()
            {
                ShowCartShop = ShowCartShop,
                offdiscount = offdiscount,
                Allpricecource = Allpricecource,
                CartShop = Model,
                Shortkey = Shortkey,
                totalprice = totalprice,
                type = type
            };
        }

        public void Getinfopagepermistion()
        {
            ViewData["Role"] = _permision.GetAllRole();
            ViewData["Permision"] = _permision.GetAllPermission();


        }
        public void Logout()
        {
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        }


        public void RefreshMenu()
        {
            ViewBag.select1 = new SelectList(_Menu.GetSelect1(), "Value", "Text");
        }
        public void RefreshNavbar()
        {
            ViewBag.select1courseNavbar = new SelectList(_Navbar.GetSelect1("آموزشی"), "Value", "Text");
            ViewBag.select1Navbar = new SelectList(_Navbar.GetSelect1(), "Value", "Text");
            try
            {
                ViewBag.select2Navbar = new SelectList(_Navbar.GetSelect2(int.Parse(_Navbar.GetSelect1().First().Value)), "Value", "Text");
            }
            catch (Exception)
            {

            }
        }
        public ActionResult GetNavbar2(int id)
        {
            var subgroup = _Navbar.GetSelect2(id);
            if (subgroup.Count() != 0)
            {
                return Json(new SelectList(subgroup, "Value", "Text"));
            }
            else
            {
                return null;
            }

        }
        public ActionResult GetSelect2(int id)
        {
            var subgroup = _Menu.GetSelect2(id);
            if (subgroup.Count() != 0)
            {
                return Json(new SelectList(subgroup, "Value", "Text"));
            }
            else
            {
                return null;
            }

        }

        [Route("panel/UploadFile")]
        public ActionResult UploadFile(IFormFile? file)
        {
            if (file != null)
            {
                if (IsExist.ExistFile("gharardad.pdf", @"wwwroot\file\") == true)
                {
                    Delete.DeleteFile("gharardad.pdf", @"wwwroot\file\");
                }
                Save.SaveFile(file, @"wwwroot\file\", "gharardad.pdf");
                return Redirect("/panel");
            }
            return Redirect("ProfileHome");

        }
        [Route("panel/UploadFileFactor")]
        public ActionResult UploadFileFactor(IFormFile? file, string namefile)
        {
            if (file != null)
            {
                if (IsExist.ExistFile(namefile + ".pdf", @"wwwroot\file\Factor\") == true)
                {
                    Delete.DeleteFile(namefile + ".pdf", @"wwwroot\file\Factor\");
                }
                Save.SaveFile(file, @"wwwroot\file\Factor\", namefile + ".pdf");
                return Redirect("/Statusface");
            }
            return Redirect("Statusface");

        }


        //ثبت نقش به کاربر
        public IActionResult AddUserRoles(string idcode, List<int> SelectListItem)
        {

            _permision.AddRole(SelectListItem, _User.getPkId(idcode));
            return Redirect("ListUser");
        }
        public bool compareuserwhitisAuthorize(string codeid)
        {
            if (User.Identity.Name == codeid)
            {
                return true;
            }
            return false;
        }
        
    }
 
}
