using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApp.Models;
using WebApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<SiteProvide>();
builder.Services.Configure<VnPayment>(builder.Configuration.GetSection("Payment:VnPayment"));
builder.Services.AddScoped<VnPaymnetService>();
builder.Services.AddDbContext<DatabaseContext>(p =>
{
    p.UseSqlServer(builder.Configuration.GetConnectionString("NStore"));
});
// builder.Services.AddDbContext<AuthContext>(p =>
// {
//     p.UseSqlServer(builder.Configuration.GetConnectionString("NStore"));
// });

builder.Services.AddIdentity<IdentityUser, IdentityRole>().AddEntityFrameworkStores<DatabaseContext>().AddDefaultTokenProviders();
// builder.Services.AddIdentity<IdentityUser, IdentityRole>().AddEntityFrameworkStores<AuthContext>().AddDefaultTokenProviders();
builder.Services.AddMvc();

builder.Services.ConfigureApplicationCookie(option =>
{
    option.LoginPath = "/auth/login";
    option.LogoutPath = "/auth/logout";
});
var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();
app.MapDefaultControllerRoute();
app.MapControllerRoute(
    name: "Area_default",
    pattern:"{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
);
app.Run();
