using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace HairSalon.Web.Data
{
	public class RoleSeeder
	{
		public static async Task SeedAsync(IServiceProvider services)
		{
			using var scope = services.CreateScope();

			var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

			string[] roleNames = { "Admin", "Customer" };

			foreach (var roleName in roleNames)
			{
				if (!await roleManager.RoleExistsAsync(roleName))
				{
					var result = await roleManager.CreateAsync(new IdentityRole(roleName));

					if (!result.Succeeded)
					{
						var errors = string.Join(", ", result.Errors.Select(e => e.Description));

						throw new Exception($"Failed to create role '{roleName}': {errors}");
					}
				}
			}
		}
	}
}
