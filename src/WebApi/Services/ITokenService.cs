using WebApi.Entities;

namespace WebApi.Services;

public interface ITokenService
{
    string CreateToken(ApplicationUser user, IList<string> roles);
}