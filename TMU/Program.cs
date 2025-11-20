using Core.TMU.Convertor;
using Core.TMU.Service.ITMUService;
using Core.TMU.Service.TMUService;
using Data.TMU.Context;
using TMU;
using DNTCaptcha.Core;
using Microsoft.AspNetCore.Authentication.Cookies;
using ShopWebFormV3.DAL;
using ShopWebFormV3.DAL.Interface;
using ShopWebFormV3.DAL.Utility;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using Core.TMU;
using Microsoft.AspNetCore.Identity;
using Org.BouncyCastle.Crypto;
using WebMarkupMin.AspNetCore6;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;

var builder = WebApplication.CreateBuilder(args);




// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();
builder.Services.AddHttpContextAccessor();
builder.Services.AddRazorPages().AddRazorRuntimeCompilation();
#region DataBase
builder.Services.AddDbContext<ContextTMU>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("ContextTMU"));
});
#endregion

#region Auturize
builder.Services.AddAuthentication(options =>
{

    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;

}).AddCookie(options =>
{
    options.LoginPath = "/Login";
    options.LogoutPath = "/Logout";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(50);


}).AddGoogle(option =>
{
    option.ClientId = "928312850487-kjevqcsoa2heov13qgn6i57r74ir2u1c.apps.googleusercontent.com";
    option.ClientSecret = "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";
});




#endregion
#region sesion
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromSeconds(360000);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
#endregion

#region minify
builder.Services.AddWebMarkupMin(
       options =>
       {
           options.AllowMinificationInDevelopmentEnvironment = true;
           options.AllowCompressionInDevelopmentEnvironment = true;
       })
       .AddHtmlMinification(
           options =>
           {
               options.MinificationSettings.RemoveRedundantAttributes = true;
               options.MinificationSettings.RemoveHttpProtocolFromAttributes = true;
               options.MinificationSettings.RemoveHttpsProtocolFromAttributes = true;
           })
       .AddHttpCompression();
#endregion
builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.ConsentCookie.IsEssential = true;
});
builder.Services.AddScoped<IIPGRepository, IPGRepository>();
builder.Services.AddScoped<IVerification, Verification>();
builder.Services.AddScoped<AuthenticationStateProvider, TestAuthStateProvider>();

builder.Services.AddTransient<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddTransient<IUser, UserRepository>();

builder.Services.AddTransient<IDiscount, DisCountRepository>();
builder.Services.AddTransient<IPermision, PermisionRepository>();
builder.Services.AddTransient<IViewRenderService, RenderViewToString>();
builder.Services.AddTransient<INews, NewsRepository>();
builder.Services.AddTransient<INavbar, NavbarRepository>();
builder.Services.AddTransient<ISlider, SliderRepository>();
builder.Services.AddTransient<IPage, PageRepository>();
builder.Services.AddTransient<Imenu, MenuRepository>();
builder.Services.AddTransient<ICourse, CourseRepository>();
builder.Services.AddTransient<IImageS, IImageSRepository>();
builder.Services.AddTransient<IFDownload, FileDownloadRepository>();
builder.Services.AddTransient<IChat, ChatRepository>();
builder.Services.AddTransient<IChatHub, ChatHub>();
builder.Services.AddTransient<IAgentHub, AgentHub>();

builder.WebHost.ConfigureKestrel(options =>
{
    // حداکثر اندازه درخواست (Request Body) را به ۲ گیگابایت می‌بره
    options.Limits.MaxRequestBodySize = 2L * 1024 * 1024 * 1024; // 2 GB
    // اگر از فرم‌های multipart استفاده می‌کنی (که معمولاً هست)
    options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(10); // اختیاری
});

builder.Services.Configure<IISServerOptions>(options =>
{
    options.MaxRequestBodySize = 2L * 1024 * 1024 * 1024; // 2 GB برای IIS/IIS Express
});

// اگر از FormOptions استفاده می‌کنی (برای multipart/form-data)
builder.Services.Configure<FormOptions>(options =>
{
    // محدودیت اندازه کل فرم
    options.MultipartBodyLengthLimit = 2L * 1024 * 1024 * 1024; // 2 GB

    // محدودیت هر فایل جداگانه (اگر می‌خوای بیشتر از 2 گیگ هم بشه می‌تونی null کنی)
    options.ValueLengthLimit = int.MaxValue;
    options.MultipartHeadersLengthLimit = int.MaxValue;
});



builder.Services.AddDNTCaptcha(options =>
{
    // options.UseSessionStorageProvider() // -> It doesn't rely on the server or client's times. Also it's the safest one.
    // options.UseMemoryCacheStorageProvider() // -> It relies on the server's times. It's safer than the CookieStorageProvider.
    options.UseCookieStorageProvider(SameSiteMode.Strict) // -> It relies on the server and client's times. It's ideal for scalability, because it doesn't save anything in the server's memory.
                                                          // .UseDistributedCacheStorageProvider() // --> It's ideal for scalability using `services.AddStackExchangeRedisCache()` for instance.
                                                          // .UseDistributedSerializationProvider()

    // Don't set this line (remove it) to use the installed system's fonts (FontName = "Tahoma").
    // Or if you want to use a custom font, make sure that font is present in the wwwroot/fonts folder and also use a good and complete font!
    .AbsoluteExpiration(minutes: 7)
    .ShowThousandsSeparators(false)
    .WithNoise(0.015f, 0.015f, 1, 0.0f)
    .WithEncryptionKey("This is my secure key!")
    .InputNames(// This is optional. Change it if you don't like the default names.
        new DNTCaptchaComponent
        {
            CaptchaHiddenInputName = "DNTCaptchaText",
            CaptchaHiddenTokenName = "DNTCaptchaToken",
            CaptchaInputName = "DNTCaptchaInputText"
        })
    .Identifier("dntCaptcha")// This is optional. Change it if you don't like its default name.
    ;
});
builder.Services.AddScoped(typeof(IGeneric<>), typeof(GenericRepository<>));
builder.Services.AddDNTCaptcha(options =>
{
    // Configure DNTCaptcha options here
});
//builder.Services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
//builder.Services.AddTransient<IDisposable, UnitOfWork>();
var app = builder.Build();


// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    //app.UseExceptionHandler("/error/404");//به طور کلی هر اروری باشد به اینجا ارجاع می دخد
//    //app.UseStatusCodePages();//معلوم می کند ارور 500 است یا 404
//    app.UseHsts(); // Use HSTS in production
//}
//else
//{
//    app.UseDeveloperExceptionPage();
//}
app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");


app.UseHsts(); // Enable HSTS (HTTP Strict Transport Security)
app.UseHttpsRedirection(); // Redirect HTTP to HTTPS
//app.UseCookiePolicy(
//            new CookiePolicyOptions
//            {
//                HttpOnly = Microsoft.AspNetCore.CookiePolicy.HttpOnlyPolicy.Always,
//                Secure = CookieSecurePolicy.Always,

//            });


app.UseStaticFiles();
app.UseWebMarkupMin();
app.MapBlazorHub();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();
app.UseBlazorFrameworkFiles();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=index}/{id?}");

app.MapRazorPages();
app.UseSession();
app.MapHub<AgentHub>("/agentHub");
app.MapHub<ChatHub>("/chatHub");
app.Run();
