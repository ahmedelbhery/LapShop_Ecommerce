using LapShop.BL;
using LapShop.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using BL;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.OpenApi.Models;
using System.Reflection;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

#region Entity FrameWork
builder.Services.AddDbContext<LapShopContext>(option => option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(option =>
{
    option.Password.RequiredLength = 8;
    option.Password.RequireNonAlphanumeric = true;
    option.Password.RequireUppercase = true;

    option.User.RequireUniqueEmail = true;

    option.Lockout.MaxFailedAccessAttempts = 5;
}).AddEntityFrameworkStores<LapShopContext>();

#endregion

#region Dependency Injection
builder.Services.AddScoped<ICategories, ClsCategories>();
builder.Services.AddScoped<IItems, ClsItems>();
builder.Services.AddScoped<IItemTypes, ClsItemTypes>();
builder.Services.AddScoped<IOs, ClsOs>();
builder.Services.AddScoped<IItemImages, ClsItemImages>();
builder.Services.AddScoped<ISalesInvoice, ClsSalesInvoice>();
builder.Services.AddScoped<ISalesInvoiceItems, ClsSalesInvoiceItems>();
builder.Services.AddScoped<ISliders, ClsSliders>();
builder.Services.AddScoped<ISetting, ClsSetting>();
builder.Services.AddScoped<IPages, ClsPages>();
#endregion

#region Seesion and Cookies
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor(); // => request & response
builder.Services.AddDistributedMemoryCache(); // => if any thing went error in session save data on server

builder.Services.ConfigureApplicationCookie(options =>
{
    options.AccessDeniedPath = "/Users/AccessDenied";
    options.Cookie.Name = "Cookie";
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(720);
    options.LoginPath = "/Users/Login";
    options.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;
    options.SlidingExpiration = true;
});
#endregion

#region Swagger
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo()
    {
        Version = "v1",
        Title = "Lap Shop Api",
        Description = "Api to access items and related categories",
        TermsOfService = new Uri("https://itlegend.net/"),
        Contact = new OpenApiContact
        {
            Email = "albheryahmed361@gmail.com",
            Name = "Ahmed Moustafa",
            Url = new Uri("https://itlegend.net/"),
        },
        License = new OpenApiLicense
        {
            Name = "Ahmed License",
            Url = new Uri("https://itlegend.net/")
        }
    });
    var xmlComment = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var fullPath = Path.Combine(AppContext.BaseDirectory, xmlComment);
    options.IncludeXmlComments(fullPath);
});
#endregion



var app = builder.Build();

if(!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}


#region Swagger UI
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/Swagger/v1/swagger.json", "v1");
    options.RoutePrefix = string.Empty;
});
#endregion

#region MiddleWares
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession(); 
#endregion

#region Routing
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
name: "admin",
pattern: "{area:exists}/{controller=Home}/{action=Index}");

   endpoints.MapControllerRoute(
name: "default",
pattern: "{controller=Home}/{action=Index}/{id?}");

}); 
#endregion


app.Run();
