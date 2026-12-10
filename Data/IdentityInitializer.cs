
using Microsoft.AspNetCore.Identity;

namespace Academia.Data;

public static class IdentityInitializer
{
    public static async Task InitializeAsync(
        IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();

        // Criar as Roles
        string[] roles =
        {
            "Administrador",
            "Personal",
            "Aluno"
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Dados do administrador inicial
        string email = Environment.GetEnvironmentVariable("ADMIN_EMAIL");
        string senha = Environment.GetEnvironmentVariable("ADMIN_PASSWORD");

        var usuario = await userManager.FindByEmailAsync(email);

        if (usuario == null)
        {
            usuario = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var resultado = await userManager.CreateAsync(usuario, senha);

            if (resultado.Succeeded)
            {
                await userManager.AddToRoleAsync(
                    usuario,
                    "Administrador");
            }
            else
            {
                throw new Exception(
                    string.Join("; ", resultado.Errors.Select(e => e.Description)));
            }
        }
        else if (!await userManager.IsInRoleAsync(usuario, "Administrador"))
        {
            await userManager.AddToRoleAsync(usuario, "Administrador");
        }
    }
}
