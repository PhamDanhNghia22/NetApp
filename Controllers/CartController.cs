using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Models;

namespace WebApp.Controllers;

public class CartController : BaseController
{
    [Authorize]
    public IActionResult Index()
    {
        string? UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(UserId))
        {
            return Redirect("/auth/login");
        }
        List<Cart> carts = Provider.Cart.GetCarts(UserId);

        return View(carts);
    }

    [HttpPost,Authorize]
    public IActionResult Add(Cart obj)
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            obj.UserId = userId;
            string? code = Guid.NewGuid().ToString().Replace("-", string.Empty);
            obj.CartCode = code;
            int ret = Provider.Cart.Save(obj);
            if (ret > 0)
            {
                return Redirect("/cart/index");
            }

        }

        return Redirect("/auth/login");

    }

    [HttpPost]
    public IActionResult Update(Cart obj)
    {
        string? UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        obj.UserId = UserId;
        int ret = Provider.Cart.Update(obj);
        if (ret > 0)
        {
            return Json(new { status = 200, mess = "Cập nhật giỏ hàng thành công" });
        }
        return Json(obj);
    }

    public IActionResult Delete(int ProductId)
    {
        string? UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (UserId != null)
        {
            int ret = Provider.Cart.Delete(UserId, ProductId);
            if (ret > 0)
            {
                return Json(new { status = 200, mess = "Xóa giỏ hàng thành công" });
            }

        }
        return Json(new { status = 500, mess = "Xóa giỏ hàng không thành công" });
    }
    
    public IActionResult VnPaymentResponse()
    {
        return View();
    }
}