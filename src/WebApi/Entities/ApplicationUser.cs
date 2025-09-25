using Microsoft.AspNetCore.Identity;

namespace WebApi.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = "";
    public string LastName  { get; set; } = "";
    public DateTime? BirthDate { get; set; }
    public bool IsActive { get; set; } = true;
}