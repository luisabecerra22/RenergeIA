using Microsoft.AspNetCore.Identity;

namespace RenergeIA.Infrastructure.Identity;

public static class DatabaseSeeder
{
    /// <summary>
    /// Crea los roles y, solo en una base de datos nueva, la primera cuenta de administrador.
    /// La contraseña NUNCA va en el código (el repositorio es público): sale de la variable de
    /// entorno <c>Seed__AdminPassword</c> (y el correo de <c>Seed__AdminEmail</c>). Si no está
    /// definida, no se crea ninguna cuenta. Una cuenta que ya existe no se toca nunca.
    /// </summary>
    public static async Task SeedRolesAndAdminAsync(
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager,
        string? adminEmail = null,
        string? adminPassword = null)
    {
        var roles = new[]
        {
            Roles.Administrador, Roles.DirectorGeneral, Roles.GerenteProyecto,
            Roles.IngenierosResidente, Roles.InspectorCalidad, Roles.CoordinadorHSE,
            Roles.AdministradorContrato, Roles.JefeAlmacen, Roles.SupervisorCampo,
            Roles.ControlCostos, Roles.Documentador, Roles.Consultor, Roles.Subcontratista
        };

        foreach (var rol in roles)
        {
            if (!await roleManager.RoleExistsAsync(rol))
                await roleManager.CreateAsync(new IdentityRole(rol));
        }

        if (string.IsNullOrWhiteSpace(adminPassword)) return;
        adminEmail = string.IsNullOrWhiteSpace(adminEmail) ? "admin@renergeia.com" : adminEmail.Trim();

        // Solo si no hay ningún administrador (base de datos nueva).
        if ((await userManager.GetUsersInRoleAsync(Roles.Administrador)).Count > 0) return;
        if (await userManager.FindByEmailAsync(adminEmail) is not null) return;

        var admin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            NombreCompleto = "Administrador del Sistema",
            Cargo = "Administrador",
            EmailConfirmed = true
        };

        var resultado = await userManager.CreateAsync(admin, adminPassword);
        if (resultado.Succeeded)
            await userManager.AddToRoleAsync(admin, Roles.Administrador);
    }
}
