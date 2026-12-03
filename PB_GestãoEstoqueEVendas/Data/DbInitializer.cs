using Microsoft.AspNetCore.Identity;
using PB_GestãoEstoqueEVendas.Models;

namespace PB_GestãoEstoqueEVendas.Data;

public sealed class DbInitializer
{
	public static async Task SeedAsync(IServiceProvider services)
	{
		var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
		var users = services.GetRequiredService<UserManager<ApplicationUser>>();

		foreach (var role in new[] { "Administrador", "Gerente", "Funcionario" })
			if (!await roles.RoleExistsAsync(role))
				await roles.CreateAsync(new IdentityRole(role));

		const string email = "admin@estoque.local";
		var admin = await users.FindByEmailAsync(email);
		if (admin is null)
		{
			admin = new ApplicationUser
			{
				UserName = email,
				Email = email,
				NomeCompleto = "Administrador do Sistema",
				EmailConfirmed = true
			};
			var result = await users.CreateAsync(admin, "Admin1234");
			if (result.Succeeded)
				await users.AddToRoleAsync(admin, "Administrador");
		}
	}
}
