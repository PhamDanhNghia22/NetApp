using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Controllers;

namespace WebApp.Admin.Controllers;

[Authorize(Roles ="Admin") ,Area("admin")]
public class DashboardController : BaseController
{
    public IActionResult Index()
    {
        return View();
    }

}