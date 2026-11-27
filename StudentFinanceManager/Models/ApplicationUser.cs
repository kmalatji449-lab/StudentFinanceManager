using Microsoft.AspNetCore.Identity;

namespace StudentFinanceManager.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = "";
}