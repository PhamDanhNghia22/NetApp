using Microsoft.AspNetCore.Mvc;
using WebApp.Admin.Controllers;
using WebApp.Models;

namespace WebApp.Controllers;

public class ShopController : BaseController
{
    public IActionResult Index()
    {
        ViewBag.Categories = Provider.Category.GetCategoriesWithSub();
        IEnumerable<Product> products = Provider.Product.GetProducts();
        return View(products);
    }

    public IActionResult ProductByCategory(int id)
    {
        ViewBag.Categories = Provider.Category.GetCategoriesWithSub();
        return View(Provider.Product.GetProductByCategory(id));
    }
}