namespace WebApi.DTOs.Users;

public class UpdateUserRequest
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public DateTime? BirthDate { get; set; }
    public bool? IsActive { get; set; }
    public string? Role { get; set; }
}