using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

public class HomeController : BaseController
{
    public IActionResult Index()
    {
        return View(Provider.Product.GetNewProducts());
    }

    public IActionResult ProductDetail(int id)
    {
        return View(Provider.Product.GetProduct(id));
    }
}