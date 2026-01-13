using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Controllers;
using WebApp.Models;

namespace WebApp.Admin.Controllers;

[Authorize(Roles ="Admin") ,Area("admin")]
public class CategoryController : BaseController
{
    public IActionResult Index()
    {

        return View(Provider.Category.GetCategories());
    }

    [HttpPost]
    public IActionResult Create(Category obj)
    {
        if (ModelState.IsValid)
        {
            int ret = Provider.Category.Add(obj);
            if (ret > 0)
            {
                return Json(new { status = 201, mess = "Thêm danh mục thành công" });
            }
        }
        return Json(new { status = 400, mess = "Thêm danh mục không thành công" });
        // return Json(obj);
    }

    public IActionResult Edit(short id)
    {
        Category? obj = Provider.Category.GetCategory(id);
        return Json(obj);

    }

    [HttpPost]
    public IActionResult Update(Category obj)
    {
        if (ModelState.IsValid)
        {
            int ret = Provider.Category.Update(obj);
            if (ret > 0)
            {
                return Json(new { status = 200, mess = "Cập nhật danh mục thành công" });
            }
        }
        return Json(new { status = 400, mess = "Cập nhật danh mục không thành công" });
    }

    // [HttpPost]
    public IActionResult Delete(short id)
    {
        List<SubCategory> list = Provider.SubCategory.GetSubCategories(id);
        int ret = 0;
        if (list != null)
        {

            ret = Provider.SubCategory.Delete(list);
            if (ret > 0)
            {
                ret = ret = Provider.Category.Delete(id);
                if (ret > 0)
                {
                    return Json(new { status = 200, mess = "Xóa danh mục thành công" });
                }
                // return Json(new { status = 200, mess = "Xóa danh mục thành công" });


            }
        }
        // return Json(list);
        return Json(new { status = 400, mess = "Xóa danh mục không thành công" });
    }

    // SubCategory


    public IActionResult SubCategory(short id)
    {
        ViewBag.SubCategory = Provider.SubCategory.GetSubCategory(id);
        ViewBag.Categories = Provider.Category.GetCategories();
        return View(Provider.SubCategory.GetSubCategories(id));
    }

    public IActionResult CreateSubCategory(SubCategory obj)
    {
        int ret = Provider.SubCategory.Add(obj);
        if (ret > 0)
        {
            if (ret > 0)
            {
                return Json(new { status = 201, mess = "Thêm danh mục thành công" });
            }
        }
        return Json(new { status = 401, mess = "Thêm danh mục không thành công" });
    }

    public IActionResult GetSubCategory(int id)
    {
        List<Category> category = Provider.Category.GetCategories();

        return Json(new { category = category, subCate = Provider.SubCategory.GetSubCategory(id) });
    }

    public IActionResult SubCategoryUpdate(SubCategory obj)
    {
        int ret = Provider.SubCategory.Update(obj);
        if (ret > 0)
        {
            if (ret > 0)
            {
                return Json(new { status = 200, mess = "Cập nhật danh mục thành công" });
            }
        }
        return Json(new { status = 401, mess = "Cập nhật mục không thành công" });
    }

    [HttpPost]
    public IActionResult SubCateDelete(int id)
    {
        int ret = Provider.SubCategory.Delete(id);
        if (ret > 0)
        {
            return Json(new { status = 200, mess = "Xóa danh mục thành công" });
        }
        return Json(new { status = 400, mess = "Xóa danh mục không thành công" });

    }
}