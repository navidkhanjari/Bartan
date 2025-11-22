using CoreLayer.Services.Configs;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;

services.AddControllersWithViews();
services.AddCookieManager();

#region (Db Context)
services.AddDbContext<DataLayer.Context.ApplicationContext>(options =>
{
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
#endregion

services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

services.AddMemoryCache();

#region (Authentication)
services.AddAuthentication(options =>
{
	options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
	options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
	options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
	options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
}).AddCookie(options =>
	{
		options.LoginPath = "/Login";
		options.LogoutPath = "/account/logout";
		options.ExpireTimeSpan = TimeSpan.FromDays(30);
		options.SlidingExpiration = true;
		options.AccessDeniedPath = "/";
	});
#endregion

#region (Services)
services.AddTransient<CoreLayer.Services.Account.IAccountService, CoreLayer.Services.Account.AccountServcie>();
services.AddTransient<CoreLayer.Services.Permission.IPermissionService, CoreLayer.Services.Permission.PermissionService>();
services.AddTransient<CoreLayer.Services.Category.ICategoryService, CoreLayer.Services.Category.CategoryService>();
services.AddTransient<CoreLayer.Services.Product.IProductService, CoreLayer.Services.Product.ProductService>();
services.AddTransient<CoreLayer.Services.Slider.ISliderService, CoreLayer.Services.Slider.SliderService>();
services.AddTransient<CoreLayer.Services.Banner.IBannerService, CoreLayer.Services.Banner.BannerService>();
services.AddTransient<CoreLayer.Services.Orders.IOrderService, CoreLayer.Services.Orders.OrderService>();
services.AddTransient<CoreLayer.Services.Post.IPostService, CoreLayer.Services.Post.PostService>();
services.AddTransient<CoreLayer.Services.Discount.IDiscountService, CoreLayer.Services.Discount.DiscountService>();
services.AddTransient<CoreLayer.Services.Admin.IAdminService, CoreLayer.Services.Admin.AdminService>();
services.AddTransient<CoreLayer.Utilities.Senders.IViewRenderService, CoreLayer.Utilities.Senders.RenderViewToString>();
services.AddTransient<CoreLayer.Utilities.Cookie.ICookieHelper, CoreLayer.Utilities.Cookie.CookieHelper>();
services.AddTransient<CoreLayer.Utilities.Senders.ISmsSender, CoreLayer.Utilities.Senders.SmsSender>();

services.AddTransient<IConfigService, ConfigService>();

#endregion



var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
	app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/ErrorHandler/{0}");

app.UseHttpsRedirection();

Rotativa.AspNetCore.RotativaConfiguration.Setup("wwwroot", wkhtmltopdfRelativePath: "Rotativa");

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllerRoute(
  name: "areas",
  pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);


app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}");




Log.Logger = new LoggerConfiguration()
						 .MinimumLevel.Debug()
						 .WriteTo.File($"{AppDomain.CurrentDomain.BaseDirectory}\\Logs\\Log.txt", rollingInterval: RollingInterval.Day, rollOnFileSizeLimit: true, fileSizeLimitBytes: 10240)
						 .CreateLogger();

app.Run();

