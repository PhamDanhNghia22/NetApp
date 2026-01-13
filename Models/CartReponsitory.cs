using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Models;

public class CartReponsitory : BaseReponsitory
{
    public CartReponsitory(DatabaseContext context) : base(context)
    {
    }

    public List<Cart> GetCarts(string UserId)
    {
        return context.carts.Include(c=>c.product).Where(c => c.UserId == UserId).ToList();
    }
    public int Save(Cart obj)
    {
        return context.Database.ExecuteSqlRaw("EXEC SaveCart @CartCode, @UserId, @ProductId, @Quantity", new SqlParameter[]
        {
            new SqlParameter("@CartCode",obj.CartCode),
            new SqlParameter("@UserId",obj.UserId),
            new SqlParameter("@ProductId",obj.ProductId),
            new SqlParameter("@Quantity",obj.Quantity),

        });
    }

    public int Update(Cart obj)
    {
        Cart? cart = context.carts.SingleOrDefault(c => c.ProductId == obj.ProductId && c.UserId == obj.UserId);
        if (cart != null)
        {
            cart.Quantity = obj.Quantity;
            context.carts.Update(cart);
        }
        return context.SaveChanges();
    }
    
    public int Delete(string UserId, int ProductId)
    {
        Cart? cart = context.carts.SingleOrDefault(c => c.ProductId == ProductId && c.UserId == UserId);
        if (cart != null)
        {
            context.carts.Remove(cart);
        }
        return context.SaveChanges();
    }
}