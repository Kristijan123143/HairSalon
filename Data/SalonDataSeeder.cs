using HairSalon.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HairSalon.Web.Data
{
	public static class SalonDataSeeder
	{
		public static async Task SeedAsync(IServiceProvider services)
		{
			using var scope = services.CreateScope();

			var context = scope.ServiceProvider
				.GetRequiredService<ApplicationDbContext>();

			if (!await context.Services.AnyAsync())
			{
				context.Services.AddRange(
					new Service
					{
						Name = "Klippning",
						Description = "Klippning inklusive tvätt och styling.",
						Price = 450m,
						DurationMinutes = 45,
						Category = "Klippning"
					},
					new Service
					{
						Name = "Hårfärgning",
						Description = "Färgning inklusive tvätt och styling.",
						Price = 950m,
						DurationMinutes = 90,
						Category = "Färgning"
					});
			}

			if (!await context.Stylists.AnyAsync())
			{
				context.Stylists.AddRange(
					new Stylist
					{
						FirstName = "Anna",
						LastName = "Lind",
						Email = "anna.lind@example.com",
						Specialization = "Klippning och styling",
						YearsOfExperience = 8,
						Bio = "Anna arbetar med klippning och personlig styling."
					},
					new Stylist
					{
						FirstName = "Erik",
						LastName = "Berg",
						Email = "erik.berg@example.com",
						Specialization = "Färgning och slingor",
						YearsOfExperience = 5,
						Bio = "Erik arbetar med hårfärgning och slingor."
					});
			}

			await context.SaveChangesAsync();
		}
	}
}