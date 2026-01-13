using Microsoft.AspNetCore.Identity;

namespace WebApp.Models;

public class UserInRole : IdentityUserRole<string>
{
    public bool IsDeleted { get; set; } = false;
    
}