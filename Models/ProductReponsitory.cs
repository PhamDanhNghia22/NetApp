using Microsoft.EntityFrameworkCore;

namespace WebApp.Models;

public class ProductReponsitory : BaseReponsitory
{
    public ProductReponsitory(DatabaseContext context) : base(context)
    {
    }

    public List<Product> GetProducts()
    {
        
        return context.products.Include(p=> p.SubCategory).ToList();
    }


    public Product? GetProduct(int Id)
    {
        return context.products.Include(p => p.SubCategory).FirstOrDefault(p => p.Id == Id);
    }

    public List<Product> Search(string q)
    {
        return context.products.Where(p => p.Name.Contains(q)).Select(p => new Product{
            Id = p.Id,
            Name = p.Name,
            ImageUrl= p.ImageUrl,
            Price = p.Price,
            Quantity = p.Quantity,
            SubCategory = p.SubCategory
        }).ToList();
    }

    public Product? GetDetail(int id)
    {
        return context.products.Find(id);
    }

    public List<Product> GetProductByCategory(int id)
    {
        return context.products.Where(p => p.subCategoryId == id && p.Id != id).ToList();
    }
    
    public List<Product> GetNewProducts()
    {
        return context.products.OrderByDescending(p => p.Id).Take(8).ToList();
    }
    public int Add(Product obj)
    {
        context.products.Add(obj);
        return context.SaveChanges();
    }

    public int Update(Product obj)
    {
        context.products.Update(obj);
        return context.SaveChanges();
    }

    public int Delete(int id)
    {
        Product? product = context.products.FirstOrDefault(p => p.Id == id);
        if (product != null)
        {
            var carts = context.carts.Where(c => c.ProductId == product.Id).ToList();
            if(carts.Any())
            {
                context.carts.RemoveRange(carts);
                
            }
            context.products.Remove(product);
            return context.SaveChanges();

        }
        return 0;
       
    
    }
    
    
}