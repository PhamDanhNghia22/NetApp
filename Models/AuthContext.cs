using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Models;

public class AuthContext : IdentityDbContext<
    IdentityUser,                     // User type
    IdentityRole,                     // Role type
    string,                           // Key type
    IdentityUserClaim<string>,
    UserInRole,                       // Custom UserRole
    IdentityUserLogin<string>,
    IdentityRoleClaim<string>,
    IdentityUserToken<string>>
{
    public AuthContext(DbContextOptions<AuthContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

         builder.Entity<UserInRole>(entity =>
        {
            entity.ToTable("AspNetUserRoles");
            //KHÔNG cấu hình khóa , vì EF đã cấu hình từ lớp cha
            entity.Property(x => x.IsDeleted).HasDefaultValue(false);
        });
    }
}