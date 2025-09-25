// Data/Seed.cs
namespace WebApi.Data;

using Microsoft.AspNetCore.Identity;
using WebApi.Entities;

public static class Seed
{
    public static async Task EnsureSeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var roleMgr = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // 1) Roles
        foreach (var role in new[] { "Admin", "User" })
        {
            if (!await roleMgr.RoleExistsAsync(role))
                _ = await roleMgr.CreateAsync(new IdentityRole<Guid>(role));
        }

        // 2) Usuario admin
        var email = "admin@demo.com";
        var admin = await userMgr.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                FirstName = "Admin",
                LastName  = "Demo",
                EmailConfirmed = true,
                IsActive = true
            };

            var created = await userMgr.CreateAsync(admin, "Admin#123");
            if (!created.Succeeded)
                throw new Exception("No se pudo crear el usuario admin: " +
                                    string.Join("; ", created.Errors.Select(e => e.Description)));
        }

        // 3) Asegurar rol Admin asignado
        if (!await userMgr.IsInRoleAsync(admin, "Admin"))
            _ = await userMgr.AddToRoleAsync(admin, "Admin");
    }
}
