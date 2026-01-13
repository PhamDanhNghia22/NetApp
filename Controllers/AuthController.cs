using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp.Models;

namespace WebApp.Controllers;

public class AuthController : Controller
{
    UserManager<IdentityUser> manager;
    SignInManager<IdentityUser> signin;
    public AuthController(UserManager<IdentityUser> manager, SignInManager<IdentityUser> signin)
    {
        this.manager = manager;
        this.signin = signin;

    }

    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterModel obj)
    {
        if (ModelState.IsValid)
        {
            IdentityResult result = await manager.CreateAsync(new IdentityUser
            {
                UserName = obj.Username,
                Email = obj.Email
            }, obj.Password);

            if (result.Succeeded)
            {
                return Redirect("/auth/login");
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(error.Code, error.Description);
            }
        }
        return View(obj);
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginModel obj)
    {
        if (ModelState.IsValid)
        {
            var user = await manager.FindByEmailAsync(obj.Email);
            if (user != null && await manager.CheckPasswordAsync(user, obj.Password))
            {
                await signin.SignInAsync(user, obj.Remember);
                return Redirect("/");
            }
        }
        return Redirect("/auth/login");
    }

    [Authorize]
    public IActionResult ChangePassword()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> ChangePassword(ChangePassword obj)
    {
        if (ModelState.IsValid)
        {
            obj.Id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(obj.Id))
            {
                var user = await manager.FindByIdAsync(obj.Id);
                if(user != null && await manager.CheckPasswordAsync(user, obj.OldPassword))
                {
                    IdentityResult result = await manager.ChangePasswordAsync(user, obj.OldPassword, obj.NewPassword);
                    if (result.Succeeded)
                    {
                        await signin.SignOutAsync();
                        return Redirect("/auth/login");
                    }
                }
            }
            
        }
        
        
        return View(obj);
    }

    public async Task<IActionResult> Logout()
    {
        await signin.SignOutAsync();
        return Redirect("/auth/login");

    }
}