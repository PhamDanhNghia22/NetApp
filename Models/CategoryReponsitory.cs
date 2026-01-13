using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Models;

public class CategoryReponsitory : BaseReponsitory
{
    public CategoryReponsitory(DatabaseContext context) : base(context)
    {
    }

    public List<Category> GetCategories()
    {
        return context.categories.ToList();
    }



    public int Add(Category obj)
    {
        context.categories.Add(obj);
        return context.SaveChanges();
    }

    public Category? GetCategory(short id)
    {
        return context.categories.Find(id);
    }

    
    public int Update(Category obj)
    {
        context.categories.Update(obj);
        return context.SaveChanges();
    }

    public int Delete(short id)
    {
        Category? obj = context.categories.Find(id);
        if (obj != null)
        {
            context.categories.Remove(obj);
            return context.SaveChanges();
        }
        return 0;
    }

    public List<Category> GetCategoriesWithSub()
    {
        List<Category> list = context.categories.Include(c => c.SubCategories).ToList();
        List<Category> categories = new List<Category>();
        foreach(Category item in list)
        {
            List<SubCategory> subs = new List<SubCategory>();
            if (item.SubCategories != null)
            {
                foreach (SubCategory sub in item.SubCategories)
                {
                    subs.Add(new SubCategory { Id = sub.Id, Name = sub.Name, CategoryId = sub.CategoryId });
                }
            }
            categories.Add(new Category {Id=item.Id, Name=item.Name,SubCategories=subs});
        }
        return categories;
    }
}