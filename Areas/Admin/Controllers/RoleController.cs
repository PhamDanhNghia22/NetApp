using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp.Controllers;
using WebApp.Models;

namespace WebApp.Admin.Controllers;

[Authorize(Roles ="Admin") ,Area("admin")]
public class RoleController : BaseController
{
    RoleManager<IdentityRole> roleManager;
    // RoleManager<IdentityUserRole> userManager;

    public RoleController(RoleManager<IdentityRole> roleManager)
    {
        this.roleManager = roleManager;
    }

    [HttpPost]
    public async Task<IActionResult> Create(RoleModel role)
    {
        if (ModelState.IsValid)
        {
            IdentityResult result = await roleManager.CreateAsync(new IdentityRole
            {
                Name = role.NameRole,
            });
            if (result.Succeeded)
            {
                return Json(new { status = 201, mess = "Thêm vai trò thành công" });
            }
        }
        return Json(new { status = 500, mess = "Thêm vai trò không thành công" });
    }

    [HttpPost]
    public IActionResult CreateUserInRole(UserInRole obj)
    {
        if (ModelState.IsValid)
        {
            int ret = Provider.Role.AddUserInRole(obj);
            if (ret > 0)
            {
                return Json(new { status = 201, mess = "Thêm vai trò người dùng thành công" });
            }
        }
        return Json(new { status = 500, mess = "Thêm vai trò người dùng không thành công" });
    }

    public IActionResult GetUserInRole(string id)
    {
        if (!string.IsNullOrEmpty(id))
        {
            List<UserInRole>? UserRoles = Provider.Role.GetUserRoles(id);
            if(UserRoles != null)
            {
                return Json(new {UserInRole= UserRoles , isChecked = true });
            }

        }
        // List<IdentityUserRole<string>> UserRoles = Provider.Role.GetUserRoles(id);
        return Json(new { isChecked = false });
    }
}