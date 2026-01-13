using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using WebApp.Models;
using WebApp.Services;

namespace WebApp.Controllers;

public class InvoiceController : BaseController
{
    VnPaymnetService service;
    public InvoiceController(VnPaymnetService service)
    {
        this.service = service;
    }
    [Authorize]
    public IActionResult Index()
    {
        ViewBag.Status = Provider.Invoice.GetStatuses();
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(userId))
        {
            List<Invoice> invoices = Provider.Invoice.GetInvoices(userId);
            return View(invoices);
        }
        return View();
        
    }
    [Authorize]
    public IActionResult Checkout()
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(userId))
        {
            ViewBag.Carts = Provider.Cart.GetCarts(userId);
        }

        return View(new Invoice{CustomerName = User.Identity.Name});
    }
    
    public IActionResult InvoiceDetails(Guid id)
    {
        return Json(new { InvoiceDetails = Provider.Invoice.GetInvoiceDetails(id)});
    }

    [HttpPost]
    public IActionResult Checkout(Invoice obj, string payment)
    {
        ModelState.Remove(nameof(obj.UserId));
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return View("/auth/login");
        }
        

        if (ModelState.IsValid)
        {


            obj.Id = Guid.NewGuid();
            obj.InvoiceDate = DateTime.Now;
            obj.UserId = userId;
            obj.StatusId = 1;
            
            List<Cart> carts = Provider.Cart.GetCarts(userId);
            List<InvoiceDetails> list = new List<InvoiceDetails>();
            foreach (var item in carts)
            {
                list.Add(new InvoiceDetails
                {
                    InvoiceId = obj.Id,
                    ProductName = item.product.Name,
                    ImageUrl = item.product.ImageUrl,
                    Price = item.product.Price,
                    Quantity = item.Quantity,
                });


            }
            obj.InvoiceDetails = list;
            int ret = Provider.Invoice.Add(obj);
            if (ret > 0)
            {
                foreach (var item in carts)
                {
                    Product? product = Provider.Product.GetProduct(item.ProductId);
                    if (product != null) product.Quantity -= item.Quantity;
                    Provider.Cart.Delete(userId, item.ProductId);
                }
                if (payment == "vnpayment")
                {
                    return Redirect(service.ToUrl(obj));

                }
                return Redirect("/invoice/index");
                // Provider.Cart.Delete(userId);
                
            }
            
        }
        ViewBag.Carts = Provider.Cart.GetCarts(userId);
        return View(obj);
    }
    public IActionResult VnPaymentResponse(VnPaymentResponse obj)
    {
        if(obj.ResponseCode == "00")
        {
            int ret = Provider.VnPaymentResponse.Add(obj);
            if (ret > 0)
            {
                return Redirect("/invoice/index");
            }
        }
        return View();
    }
}