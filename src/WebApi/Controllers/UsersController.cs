using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.DTOs.Users;
using WebApi.Entities;
using WebApi.Exceptions;
using WebApi.Enums;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : BaseController
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly ILogger<UsersController> _logger;
    private readonly IMapper _mapper;

    public UsersController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole<Guid>> roleManager, ILogger<UsersController> logger, IMapper mapper)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
        _mapper = mapper;
    }

    [HttpGet]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
    {
        _logger.LogInformation("Obteniendo todos los usuarios");
        var users = _userManager.Users.ToList();
        var result = new List<UserDto>();

        foreach (var user in users)
        {
            var dto = _mapper.Map<UserDto>(user);
            dto.Roles = await _userManager.GetRolesAsync(user);
            result.Add(dto);
        }

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [Authorize]
    public async Task<ActionResult<UserDto>> GetById(Guid id)
    {
        _logger.LogInformation("Obteniendo usuario {@UserId}", id);
        var callerId = GetCurrentUserId();
        if (callerId is null) return Unauthorized();

        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user is null) throw new NotFoundException(nameof(User), id.ToString());

        if (!IsAdmin() && callerId != user.Id) return Forbid();

        var dto = _mapper.Map<UserDto>(user);
        dto.Roles = await _userManager.GetRolesAsync(user);

        return Ok(dto);
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<UserDto>> Create([FromBody] CreateUserRequest req)
    {
        _logger.LogInformation("Creando nuevo usuario {@Email}", req.Email);
        if (!IsValidRole(req.Role))
            return BadRequest("Role inválido. Usa 'Admin' o 'User'.");

        var exists = await _userManager.FindByEmailAsync(req.Email);
        if (exists is not null) return Conflict("Email ya registrado.");

        var user = _mapper.Map<ApplicationUser>(req);

        var created = await _userManager.CreateAsync(user, req.Password);
        if (!created.Succeeded)
            return BadRequest(string.Join("; ", created.Errors.Select(e => e.Description)));

        if (!await _roleManager.RoleExistsAsync(req.Role))
            await _roleManager.CreateAsync(new IdentityRole<Guid>(req.Role));

        var roleRes = await _userManager.AddToRoleAsync(user, req.Role);
        if (!roleRes.Succeeded)
            return BadRequest(string.Join("; ", roleRes.Errors.Select(e => e.Description)));

        var dto = _mapper.Map<UserDto>(user);
        dto.Roles = await _userManager.GetRolesAsync(user);

        return CreatedAtAction(nameof(GetById), new { id = user.Id }, dto);
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<ActionResult<UserDto>> Update(Guid id, [FromBody] UpdateUserRequest req)
    {
        _logger.LogInformation("Actualizando usuario {@UserId}", id);
        var callerId = GetCurrentUserId();
        if (callerId is null) return Unauthorized();

        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user is null) throw new NotFoundException(nameof(User), id.ToString());

        var admin = IsAdmin();
        if (!admin && callerId != user.Id) return Forbid();

        _mapper.Map(req, user);

        if (admin)
        {
            if (req.IsActive.HasValue) user.IsActive = req.IsActive.Value;

            if (!string.IsNullOrWhiteSpace(req.Role))
            {
                if (!IsValidRole(req.Role!))
                    return BadRequest("Role inválido. Usa 'Admin' o 'User'.");

                var currentRoles = await _userManager.GetRolesAsync(user);
                if (!currentRoles.Contains(req.Role!))
                {
                    var rm = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                    if (!rm.Succeeded) return BadRequest(string.Join("; ", rm.Errors.Select(e => e.Description)));

                    if (!await _roleManager.RoleExistsAsync(req.Role!))
                        await _roleManager.CreateAsync(new IdentityRole<Guid>(req.Role!));

                    var add = await _userManager.AddToRoleAsync(user, req.Role!);
                    if (!add.Succeeded) return BadRequest(string.Join("; ", add.Errors.Select(e => e.Description)));
                }
            }
        }

        var upd = await _userManager.UpdateAsync(user);
        if (!upd.Succeeded)
            return BadRequest(string.Join("; ", upd.Errors.Select(e => e.Description)));

        var dto = _mapper.Map<UserDto>(user);
        dto.Roles = await _userManager.GetRolesAsync(user);

        return Ok(dto);
    }

    [HttpPut("{id:guid}/password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword(Guid id, [FromBody] ChangePasswordRequest req)
    {
        _logger.LogInformation("Cambiando contraseña de usuario {@UserId}", id);
        var callerId = GetCurrentUserId();
        if (callerId is null) return Unauthorized();
        if (callerId != id && !IsAdmin()) return Forbid(); 

        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user is null) throw new NotFoundException(nameof(User), id.ToString());

        var res = await _userManager.ChangePasswordAsync(user, req.CurrentPassword, req.NewPassword);
        if (!res.Succeeded)
            return BadRequest(string.Join("; ", res.Errors.Select(e => e.Description)));

        return NoContent();
    }

    [HttpPut("{id:guid}/password/admin")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> AdminResetPassword(Guid id, [FromBody] AdminResetPasswordRequest req)
    {
        _logger.LogInformation("Reiniciando contraseña de usuario {@UserId}", id);
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user is null) throw new NotFoundException(nameof(User), id.ToString());

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var res = await _userManager.ResetPasswordAsync(user, token, req.NewPassword);

        if (!res.Succeeded)
            return BadRequest(string.Join("; ", res.Errors.Select(e => e.Description)));

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Eliminando usuario {@UserId}", id);
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user is null) throw new NotFoundException(nameof(User), id.ToString());

        user.IsActive = false;
        var upd = await _userManager.UpdateAsync(user);
        if (!upd.Succeeded)
            return BadRequest(string.Join("; ", upd.Errors.Select(e => e.Description)));

        return NoContent();
    }
}