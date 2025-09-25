namespace WebApi.Enums;


public static class UserRoles
{
    public const string Admin = "Admin";
    public const string User = "User";
    
    public static readonly string[] All = { Admin, User };
    
    public static bool IsValid(string role) => All.Contains(role);
}