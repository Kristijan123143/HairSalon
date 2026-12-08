using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace HairSalon.Web.Data
{
	public class AdminSeeder
	{
		//Assigns the Admin role to the existing account identified by the configured email.
		//Leaves the role membership unchanged if the account is already an administrator.
		public static async Task SeedAsync(IServiceProvider services, string email)
		{
			using var scope = services.CreateScope();

			var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

			var user = await userManager.FindByEmailAsync(email.Trim());

			if (user == null)
			{
				throw new InvalidOperationException("The configured admin account was not found.");
			}

			if (await userManager.IsInRoleAsync(user, "Admin"))
			{
				return;
			}

			var result = await userManager.AddToRoleAsync(user, "Admin");

			if (!result.Succeeded)
			{
				var errors = string.Join(", ", result.Errors.Select(error => error.Description));
				throw new InvalidOperationException($"Failed to assign the admin role to the user: {errors}");
			}
		}
	}
}
