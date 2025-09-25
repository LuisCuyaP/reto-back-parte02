

namespace WebApi.DTOs;

public class LoginResponse
{
    public string AccessToken { get; set; } = "";
    public UserDto User { get; set; } = new();
}