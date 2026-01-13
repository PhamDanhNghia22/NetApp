using Microsoft.AspNetCore.Mvc;
using WebApp.Models;

namespace WebApp.Controllers;

public class BaseController : Controller
{
    SiteProvide? provide;
    protected SiteProvide Provider => provide ??= HttpContext.RequestServices.GetRequiredService<SiteProvide>();
}