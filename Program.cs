using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Localization.Routing;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using XPertWebApp;
using XPertWebApp.DataAccess;
using XPertWebApp.Utility;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//Url to lowercase
builder.Services.AddRouting(options => options.LowercaseUrls = true);

builder.Services.AddSession();

//DB Context
var connectionString = builder.Configuration.GetConnectionString("SqlConnection");

//builder.Services.AddDbContext<MySqlServerDbContext>(
//    options => options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddDbContext<MySqlServerDbContext>(
    options => options.UseSqlServer(connectionString));


//builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
//    options.LoginPath = "/login"
//);

//builder.Services.AddAuthorization(options =>
//    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"))
//);

#region New class scope
builder.Services.AddScoped<MailService>(); // Use AddScoped, AddTransient, or AddSingleton based on your requirements
builder.Services.AddScoped<RequestLogger>(); // Use AddScoped, AddTransient, or AddSingleton based on your requirements
builder.Services.AddScoped<NotificationService>(); // Use AddScoped, AddTransient, or AddSingleton based on your requirements

#endregion

// Add IHttpContextAccessor
builder.Services.AddHttpContextAccessor();

builder.Services.AddAuthentication("CustomAuthentication")
                    .AddScheme<AuthenticationSchemeOptions, CustomAuthenticationHandler>("CustomAuthentication", options => { });

//Localization
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new List<CultureInfo>
            {
                new CultureInfo(name:"en"),
                new CultureInfo(name:"es"),
                new CultureInfo(name:"zh-CN")
            };

    options.DefaultRequestCulture = new RequestCulture("en-US");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
    options.FallBackToParentCultures = true;
    options.FallBackToParentUICultures = true;

    //options.RequestCultureProviders.Insert(0, new CookieRequestCultureProvider());
});

builder.Services.AddMvc()
    .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
    .AddDataAnnotationsLocalization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession();
app.UseMiddleware<SessionCheckMiddleware>();

app.UseMiddleware<CultureRedirectMiddleware>();

app.UseMiddleware<ErrorMiddleware>();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "login",
//    defaults: new { controller = "Login", action = "Login" });

//Localization
var supportedCultures = new[]
    {
       new CultureInfo(name:"en"),
       new CultureInfo(name:"es"),
       new CultureInfo(name:"zh-CN")
    };
var requestLocalizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};

var requestProvider = new RouteDataRequestCultureProvider();
requestLocalizationOptions.RequestCultureProviders.Insert(index: 0, requestProvider);

app.UseRequestLocalization(requestLocalizationOptions);

app.MapControllerRoute(

    name: "default",
    pattern: "{culture}/{controller=Login}/{action=Index}/{id?}");

app.Run();
