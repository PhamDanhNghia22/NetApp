using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace WebApp.Models;

public class DatabaseContext :  IdentityDbContext<
    IdentityUser,                     // User type
    IdentityRole,                     // Role type
    string,                           // Key type
    IdentityUserClaim<string>,
    UserInRole,                       // Custom UserRole
    IdentityUserLogin<string>,
    IdentityRoleClaim<string>,
    IdentityUserToken<string>>

{
    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

    // DbSet đại diện cho các bảng, 
    public DbSet<Category> categories { get; set; }
    public DbSet<SubCategory> subCategories { get; set; }

    public DbSet<Product> products { get; set; }
    public DbSet<Cart> carts { get; set; }
    public DbSet<Status> status { get; set; }
    public DbSet<Invoice> invoices{ get; set; } 
    public DbSet<InvoiceDetails> invoiceDetails{ get; set; } 
    public DbSet<UserInRole> userInRoles { get; set; }
    public DbSet<VnPaymentResponse> vnPaymentResponses { get; set; }
    // Cấu hình mapping nếu cần
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
         builder.Entity<UserInRole>(entity =>
        {
            entity.ToTable("AspNetUserRoles");
            entity.Property(x => x.IsDeleted).HasDefaultValue(false);
        });
    }

}