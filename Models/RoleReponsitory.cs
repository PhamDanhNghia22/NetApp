using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Models;

public class RoleReponsitory : BaseReponsitory
{
    public RoleReponsitory(DatabaseContext context) : base(context)
    {
    }

    // public List<UserInRole> GetRoles()
    // {
    //     return context.userInRoles.ToList();
    // }
    public int AddUserInRole(UserInRole obj)
    {
        return context.Database.ExecuteSqlRaw("EXEC AddUserInRole @UserId,@RoleId", new SqlParameter[]
        {
            new SqlParameter("@UserId", obj.UserId),
            new SqlParameter("@RoleId", obj.RoleId),
        });
    }
    
    public List<UserInRole> GetUserRoles(string id)
    {
        return context.userInRoles.Where(ur=>ur.UserId==id && !ur.IsDeleted).ToList();
    }
}