
using WebApp.Models;
namespace WebApp.Models;
public class VnPaymentResponseReponsitory : BaseReponsitory
{
    public VnPaymentResponseReponsitory(DatabaseContext context) : base(context)
    {
    }

    public int Add(VnPaymentResponse obj)
    {
        context.vnPaymentResponses.Add(obj);
        return context.SaveChanges();
    }
}