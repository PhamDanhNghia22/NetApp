using Microsoft.AspNetCore.Identity;

namespace WebApp.Models;

public class UserReponsitory : BaseReponsitory
{
    public UserReponsitory(DatabaseContext context) : base(context)
    {
    }

    public List<IdentityUser> GetUsers()
    {
        return context.Users.ToList();
    }
}