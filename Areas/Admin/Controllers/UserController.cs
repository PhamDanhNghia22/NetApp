using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp.Controllers;
using WebApp.Models;

namespace WebApp.Admin.Controllers;
[Authorize(Roles ="Admin") ,Area("admin")]
public class UserController : BaseController
{
    RoleManager<IdentityRole> roleManager;
    public UserController(RoleManager<IdentityRole> roleManager) => this.roleManager = roleManager;
    public IActionResult Index()
    {
        ViewBag.Roles = roleManager.Roles.ToList();
        ViewBag.Users = Provider.User.GetUsers();
        return View();
    }

}