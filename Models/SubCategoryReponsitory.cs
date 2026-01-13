using Microsoft.EntityFrameworkCore;

namespace WebApp.Models;

public class SubCategoryReponsitory : BaseReponsitory
{
    public SubCategoryReponsitory(DatabaseContext context) : base(context)
    {
    }

    public List<SubCategory> GetSubCategories()
    {
        return context.subCategories.ToList();
    }   
    public List<SubCategory> GetSubCategories(short CateogryId)
    {
        return context.subCategories.Where(sub => sub.CategoryId == CateogryId).Include(sub=>sub.Category).ToList();
    }   


    public int Add(SubCategory obj)
    {
        context.subCategories.Add(obj);
        return context.SaveChanges();
    }

    public SubCategory? GetSubCategory(int id)
    {
        return context.subCategories.Find(id);
    }
    

    public int Update(SubCategory obj)
    {
        context.subCategories.Update(obj);
        return context.SaveChanges();
    }

    public int Delete(int id)
    {
        SubCategory? subCategory = context.subCategories.Find(id);
        if (subCategory != null)
        {
            context.subCategories.Remove(subCategory);
            return context.SaveChanges();
        }
        return 0;
    }
    public int Delete(List<SubCategory> sub)
    {
        foreach (SubCategory item in sub) {
            context.subCategories.Remove(item);
        }
        return context.SaveChanges();
    }
}