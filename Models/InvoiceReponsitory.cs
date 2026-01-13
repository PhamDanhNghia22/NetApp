using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace WebApp.Models;

public class InvoiceReponsitory : BaseReponsitory
{
    public InvoiceReponsitory(DatabaseContext context) : base(context)
    {
    }

    public List<Invoice> GetInvoices()
    {
        return context.invoices.Include(i => i.Status).OrderByDescending(p=>p.Id)
        .Select(i=> new Invoice
        {
            Id = i.Id,
            CustomerName = i.CustomerName,
            Address = i.Address,
            Phone = i.Phone,
            InvoiceDate = i.InvoiceDate,
            Amount = i.Amount
        }).ToList();
    }
    public List<Invoice> GetInvoices(string userId)
    {
        return context.invoices.Include(i => i.Status).Where(i=>i.UserId ==userId).ToList();
    }

    public List<Status> GetStatuses() => context.status.ToList();
    public Invoice? GetInvoice(string userId)
    {
        return context.invoices.Include(i=>i.Status).FirstOrDefault(i=>i.UserId == userId);
    }

    public IEnumerable<InvoiceDetails> GetInvoiceDetails(Guid id)
    {
        return context.invoiceDetails.Where(i => i.InvoiceId == id).ToList();
    }
    
    public int Add(Invoice obj)
    {
        context.invoices.Add(obj);
        return context.SaveChanges();
    }

    


    public int Update(Guid id, short StatusId)
    {
        Invoice? obj = context.invoices.FirstOrDefault(i => i.Id == id);
        if (obj != null)
        {
            obj.StatusId = StatusId;
            context.invoices.Update(obj);
            return context.SaveChanges();
        }
        return 0;
    }

}