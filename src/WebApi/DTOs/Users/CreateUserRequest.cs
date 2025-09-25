namespace WebApi.DTOs.Users;

public class CreateUserRequest
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public DateTime? BirthDate { get; set; }
    public bool IsActive { get; set; } = true;
    /// Role esperado: "Admin" o "User" (por defecto "User")
    public string Role { get; set; } = "User";
}