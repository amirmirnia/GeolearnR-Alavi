using Core.TMU.Context;
using Core.TMU.Convertor;
using Core.TMU.Genarator;
using Core.TMU.Security;
using Core.TMU.Sender;
using Core.TMU.Service.ITMUService;
using Data.TMU.Model;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using DNTCaptcha.Core;
using Data.TMU.User;
using Microsoft.AspNetCore.Identity;
using Core.TMU.Service;
using Core.TMU;
using Microsoft.AspNetCore.Authentication.Google;
using Data.TMU.Model.Course;

namespace TMU.Controllers
{
    //[AutoValidateAntiforgeryToken]
    public class AccountController : Controller
    {

        private IUser _User;
        private IGeneric<User> _gUser;
        private IViewRenderService _renderService;
        private IGeneric<Useronline> _gUseronline;
        public AccountController(IUser User, IViewRenderService renderService, IGeneric<User> gUser, IGeneric<Useronline> gUseronline)
        {
            _User = User;
            _renderService = renderService;
            _gUseronline = gUseronline;
            _gUser = gUser;
        }

        //[HttpGet]
        //public IActionResult SignIn()
        //{
        //    return Challenge(new AuthenticationProperties { RedirectUri = "/" }, GoogleDefaults.AuthenticationScheme);
        //}
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> SignOut()
        //{
        //    await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        //    return RedirectToAction("Index", "Home");
        //}




        #region login
        [Route("Login/{id?}")]
        public IActionResult Login(string returnUrl, bool IsResetpassword = false,int id=0)
        {
            ViewBag.error = "";
            if (id==1)
            {
                ViewBag.error = "کاربری یافت نشد";
            }
            else if(id==2)
            {
                ViewBag.error = "حساب کاربری شما فعال نمی باشد";
            }
            ViewBag.returnUrl = returnUrl;
            ViewBag.IsResetpassword = IsResetpassword;
            return View();
        }

        [Route("Login")]
        [HttpPost]
        //[ValidateDNTCaptcha(ErrorMessage = "CAPTCHA validation failed.")]
        [ValidateDNTCaptcha(ErrorMessage = "کد امنیتی را درست وارد کنید")]
        public IActionResult Login(LoginViewModel login, string? returnUrl)
        {

            if (!ModelState.IsValid)
            {
                return View(login);
            }


            var user = _User.LoginUser(login);
            if (user != null )
            {
                if (user.IsActive && user.IsDelete==false)
                {
                    var claims = new List<Claim>()
                    {
                        new Claim(ClaimTypes.NameIdentifier,user.FullName.ToString()),
                        new Claim(ClaimTypes.Name,user.IdCode),

                    };
                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);

                    var properties = new AuthenticationProperties
                    {
                        IsPersistent = login.RememberMe
                    };
                    HttpContext.SignInAsync(principal, properties);
                    if (Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    return Redirect("/");
                }
                else
                {
                    ModelState.AddModelError("Email", "حساب کاربری شما فعال نمی باشد");
                }
            }
            ModelState.AddModelError("Email", "کاربری با مشخصات وارد شده یافت نشد");
            return View(login);
        }

        #endregion

        #region register
        [Route("Register")]
        public IActionResult Register()
        {
            return View();
        }
        [Route("Register")]
        [HttpPost]
        public IActionResult Register(registerUser user)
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
            AddUser(user);
            return View("Confirm", user);
        }


        public IActionResult Confirm()
        {
            return View();
        }
        #endregion

        #region Logout
        [Route("Logout")]
        public async Task<IActionResult> Logout()
        {
            //await _chatHub.Stopconnection(User.Identity.Name);
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Redirect("/Login");
        }
        #endregion 
        #region ActiveEmail

        public IActionResult ActiveEmail(String id)
        {

            ViewBag.IsActiv = _User.ActiveUser(id);
            return Redirect("/Login");
        }

        #endregion

        #region google-login
        [Route("provider/{provider}")]
        public IActionResult GetProvider(string provider)
        {
            var redirectUrl = Url.RouteUrl("ExternalLogin", Request.Scheme);
            var props = new AuthenticationProperties { RedirectUri = redirectUrl };
            return Challenge(props, GoogleDefaults.AuthenticationScheme);
        }
        [Route("external-login", Name = "ExternalLogin")]
        public async Task<IActionResult> ExternalLogin()
        {
            var response = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (response.Principal == null) return BadRequest();

            var name = response.Principal.FindFirstValue(ClaimTypes.Name);
            var givenName = response.Principal.FindFirstValue(ClaimTypes.GivenName);
            var email = response.Principal.FindFirstValue(ClaimTypes.Email);
            // Handle the authenticated user's information here

            var user = _gUser.GetEntity(p => p.Email == email);

            if (user != null)
            {
                if (user.IsActive && user.IsDelete == false)
                {
                    var claims = new List<Claim>()
                        {
                            new Claim(ClaimTypes.NameIdentifier,user.FullName.ToString()),
                            new Claim(ClaimTypes.Name,user.IdCode),

                        };
                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);
                    var properties = new AuthenticationProperties
                    {
                        IsPersistent = false
                    };
                    HttpContext.SignInAsync(principal, properties);
                    return Redirect("/");
                }
                else
                {
                    ModelState.AddModelError("Email", "حساب کاربری شما فعال نمی باشد");
                    return Redirect("/Login/2");
                }
            }
            ModelState.AddModelError("Email", "کاربری با مشخصات وارد شده یافت نشد");
            return Redirect("/Login/1");

            return Ok();
        }
        #endregion
        #region google Register
        [Route("Rprovider/{provider}")]
        public IActionResult GetRProvider(string provider)
        {
            var redirectUrl = Url.RouteUrl("ExternalRegister", Request.Scheme);
            var props = new AuthenticationProperties { RedirectUri = redirectUrl };
            return Challenge(props, GoogleDefaults.AuthenticationScheme);
        }
        [Route("external-Register", Name = "ExternalRegister")]
        public async Task<IActionResult> ExternalRegister()
        {
            var response = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (response.Principal == null) return BadRequest();
            if (!IsUser(response.Principal.FindFirstValue(ClaimTypes.Email)))
            {
                var key = ShortLink.Make(10);
                while (_User.FindUsers(key.ToString()))//چنین کدی وجود داشت
                {
                    key = ShortLink.Make(10);
                }
                var pass = ShortLink.Make(5);
                registerUser user = new registerUser
                {
                    Email = response.Principal.FindFirstValue(ClaimTypes.Email),
                    FullName = response.Principal.FindFirstValue(ClaimTypes.Name),
                    IdCode = key,
                    IsNormalUser = false,
                    Password = pass,
                    RePassword = pass,
                    Mobile="0911111111"

                };
                AddUser(user);
                return View("Confirm", user);
            }
            return Redirect("/Login");

        }
        #endregion

        void AddUser(registerUser user)
        {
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
                IsNormalUser = user.IsNormalUser,
                post = "0"
            };
            if (_User.GetAllUser(1, null, null, null, null, 7).Listuser.Count == 0)
            {
                AddUser.IsAdmin = true;
            }
            _User.AddUser(AddUser);
            //Unit.Save();
            var Body = _renderService.RenderToStringAsync("_ActiveEmail", AddUser);
            SendEmail.Send(user.Email, "فعال سازی پنل سایت GeoLearnR ", Body);
        }
        bool IsUser(string email)
        {
            var user = _gUser.GetEntity(p => p.Email == email);
            if (user == null) { return false; }else { return true; }
        }
    }
}
