using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Controllers;

namespace WebApp.Admin.Controllers;
[Area("admin") ,Authorize(Roles ="Admin")]
public class InvoiceController : BaseController
{

    public IActionResult Index()
    {
        ViewBag.Status = Provider.Invoice.GetStatuses();
        return View(Provider.Invoice.GetInvoices());
    }

    public IActionResult InvoiceDetails(Guid id)
    {
        return Json(new { InvoiceDetails = Provider.Invoice.GetInvoiceDetails(id)});
    }
    
    public IActionResult Update(Guid id, short StatusId)
    {
        int ret = Provider.Invoice.Update(id, StatusId);
        if(ret > 0)
        {
            return Json(new { status = 200, mess="Cập nhật thành công"});
        }
        return Json(new { status = 401, mess="Cập nhật không thành công"});
    }
    
}