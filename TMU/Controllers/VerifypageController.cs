using Core.TMU.Genarator;
using Core.TMU.Service.ITMUService;
using Data.TMU.Model.FileDownload;
using Data.TMU.Model.Wallet;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using ShopWebFormV3.DAL.Interface;
using ShopWebFormV3.Models;
using System.Net.Http;
using System.Threading.Tasks;

namespace ShopWebFormV3.Controllers
{
    public class VerifypageController : Controller
    {


        private readonly IVerification _verification;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private IUser _user;
        private ICourse _course;
        private IFDownload _IFileDownload;
        private IGeneric<Wallet> _gwallet;

        public VerifypageController(IVerification _verification, IHttpContextAccessor httpContextAccessor, IFDownload IFileDownload, IUser User, IGeneric<Wallet> gwallet, ICourse course)
        {


            this._verification = _verification;
            _httpContextAccessor = httpContextAccessor;
            _IFileDownload = IFileDownload;
            _user = User;
            _gwallet = gwallet;
            _course = course;
        }





        public async Task<IActionResult> Verify()
        {

            try
            {


                RequestVerify requestVerify = new RequestVerify();


                //شماره ترمینال 
                requestVerify.terminalId = _httpContextAccessor.HttpContext.Response.HttpContext.Request.Form["acceptorId"].ToString().Substring(7, 8);


                //مقدار
                requestVerify.Amount = _httpContextAccessor.HttpContext.Response.HttpContext.Request.Form["Amount"];

                //شماره ارجاع 
                requestVerify.retrievalReferenceNumber = _httpContextAccessor.HttpContext.Response.HttpContext.Request.Form["retrievalReferenceNumber"];

                //توکن
                requestVerify.tokenIdentity = _httpContextAccessor.HttpContext.Response.HttpContext.Request.Form["token"];

                // شماره سند/ پیگیری
                requestVerify.systemTraceAuditNumber = _httpContextAccessor.HttpContext.Response.HttpContext.Request.Form["systemTraceAuditNumber"];


                //ریسپانس کد
                requestVerify.responseCode = _httpContextAccessor.HttpContext.Response.HttpContext.Request.Form["responseCode"];
               await  btnVerification_Click(requestVerify);
                return View(requestVerify);


            }
            catch (System.Exception ex)
            {

                throw ex;
            }



        }



        public async Task btnVerification_Click(RequestVerify requestVerify)
        {


            string response = "";


            try
            {


                if (!string.IsNullOrEmpty(requestVerify.responseCode) && requestVerify.responseCode == "00")
                {



                    response = await _verification.btnVerification_Click(requestVerify);
                    var resp = await _user.GetresponsefrombankIrankish(requestVerify.responseCode);
                    await _user.AddToWalletIranKish(requestVerify, resp.Item1);//درست یا غلط بودن پرداخت wallet
                    var idwalet = await _user.GetIdwallet(requestVerify.tokenIdentity);//گرفتن ای دی در دیتا بیس wallet
                    if (resp.Item1)
                    {
                        string[] ListType = SpelitTag.tag(_gwallet.GetById(idwalet).Type);//تعین نوع محصول
                        int i = 0;
                        foreach (var item in SpelitTag.tag(_gwallet.GetById(idwalet).CourseId))//اضافه کردن تک تک دوره به کاربر
                        {
                            if (item != "" && ListType[i] == "course")
                            {
                                _course.AddCoursUser(_user.FindUser(_gwallet.GetById(idwalet).UserId).IdCode, int.Parse(item));
                            }
                            if (item != "" && ListType[i] == "FD")
                            {
                                _IFileDownload.AddFileDownloadUser(_user.FindUser(_gwallet.GetById(idwalet).UserId).IdCode, int.Parse(item));
                            }
                        }
                    }
                    ViewBag.response = response;


                }

                else
                {


                    response = await _verification.btnVerification_Click(requestVerify);
                    ViewBag.response = response;

                }


            }
            catch (System.Exception ex)
            {



                throw ex;



            }




            //return View();



        }



    }
}
