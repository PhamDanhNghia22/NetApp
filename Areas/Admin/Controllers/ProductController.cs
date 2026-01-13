using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Controllers;
using WebApp.Models;
using WebApp.Services;

namespace WebApp.Admin.Controllers;

[Authorize(Roles = "Admin"), Area("admin")]
public class ProductController : BaseController
{

    public IActionResult Index()
    {
        ViewBag.SubCategories = Provider.SubCategory.GetSubCategories();
        return View(Provider.Product.GetProducts());
    }


    public IActionResult Create()
    {
        ViewBag.SubCategories = Provider.SubCategory.GetSubCategories();
        return View();
    }

    public IActionResult Detail(int id)
    {
        return Json(Provider.Product.GetDetail(id));

    }



    public IActionResult Edit(int id)
    {
        ViewBag.SubCategories = Provider.SubCategory.GetSubCategories();
        Product? product = Provider.Product.GetProduct(id);
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }


    public IActionResult Search(string q)
    {
        ViewBag.SubCategories = Provider.SubCategory.GetSubCategories();
        // var query= Provider.Product.GetProducts();
        return Json(Provider.Product.Search(q));
        
    }
    [HttpPost]
    public IActionResult Create(Product obj, IFormFile f)
    {

        if (ModelState.IsValid)
        {


            string root = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");
            obj.ImageUrl = Helper.Upload(f, root);
            int ret = Provider.Product.Add(obj);
            if (ret > 0)
            {
                return Json(new { status = 201, mess = "Thêm sản phẩm thành công" });
            }
        }
        ViewBag.SubCategories = Provider.SubCategory.GetSubCategories();
        return Json(new { status = 401, mess = "Thêm sản phẩm không thành công" });
    }

    [HttpPost]
    public IActionResult Edit(Product obj, IFormFile f)
    {
        ModelState.Remove(nameof(f));
        if (ModelState.IsValid)
        {
            if (obj.ImageUrl != null && f != null)
            {
                string oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products", obj.ImageUrl);
                if (System.IO.File.Exists(oldPath))
                {
                    System.IO.File.Delete(oldPath);
                }
                string root = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");
                obj.ImageUrl = Helper.Upload(f, root);


            }
            int ret = Provider.Product.Update(obj);
            if (ret > 0) return Json(new { status = 200, mess = "Cập nhật sản phẩm thành công" });
        }
        ViewBag.SubCategories = Provider.SubCategory.GetSubCategories();
        return Json(obj);
    }

    // public IActionResult Delete(int id)
    // {
    //     return View(Provider.Product.GetDetail(id));
    // }

    [HttpPost]
    public IActionResult Delete(int id, string imageUrl)
    {
        try
        {
            if (!string.IsNullOrEmpty(imageUrl))Helper.DeleteFile(imageUrl);
            
            int ret = Provider.Product.Delete(id);
            if (ret > 0)
            {
                return Json(new { status = 200, mess = "Xóa sản phẩm thành công" });
            }

            return Json(new { status = 400, mess = "Xóa sản phẩm không thành công" });
        }
        catch (Exception ex)
        {

            return Json(new { status = 500, mess = "Lỗi: " + ex.Message });
        }
    }


}