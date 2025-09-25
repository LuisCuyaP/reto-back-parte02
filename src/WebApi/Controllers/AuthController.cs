using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Entities;
using WebApi.Enums;
using WebApi.Services;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        ITokenService tokenService,
        ILogger<AuthController> logger)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _tokenService = tokenService;
        _logger = logger;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest req)
    {
        _logger.LogInformation("Intento de login para {@Email}", req.Email);
       var user = await _userManager.FindByEmailAsync(req.Email);
       if (user is null)
           return Unauthorized("Credenciales invalidas.");
   
       if (!user.IsActive)
       {
           var pd = new ProblemDetails { Title = "Usuario no está activo.", Status = StatusCodes.Status403Forbidden };
           pd.Extensions["code"] = "USER_INACTIVE";
           return StatusCode(StatusCodes.Status403Forbidden, pd);
       }
   
       var check = await _signInManager.CheckPasswordSignInAsync(user, req.Password, lockoutOnFailure: false);
       if (!check.Succeeded)
           return Unauthorized("Credenciales invalidas.");
   
       var roles = await _userManager.GetRolesAsync(user);
       var isAdmin = roles.Any(r => string.Equals(r, UserRoles.Admin, StringComparison.OrdinalIgnoreCase));
       if (!isAdmin)
       {
           var pd = new ProblemDetails { Title = "Solo los roles Admin pueden loguearse.", Status = StatusCodes.Status403Forbidden };
           pd.Extensions["code"] = "ROLE_NOT_ALLOWED";
           return StatusCode(StatusCodes.Status403Forbidden, pd);
       }
   
       var token = _tokenService.CreateToken(user, roles);
       return Ok(new LoginResponse
       {
           AccessToken = token,
           User = new UserDto
           {
               Id = user.Id,
               Email = user.Email ?? "",
               UserName = user.UserName ?? "",
               FirstName = user.FirstName,
               LastName = user.LastName,
               BirthDate = user.BirthDate,
               IsActive = user.IsActive,
               Roles = roles
           }
       });
    }
}
