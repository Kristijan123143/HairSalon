using HairSalon.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HairSalon.Web.Data
{
	public class ApplicationDbContext(
		DbContextOptions<ApplicationDbContext> options)
		: IdentityDbContext<ApplicationUser>(options)
	{
		public DbSet<Service> Services => Set<Service>();
		public DbSet<Stylist> Stylists => Set<Stylist>();
		public DbSet<Appointment> Appointments => Set<Appointment>();

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			modelBuilder.Entity<Service>()
				.Property(service => service.Price)
				.HasPrecision(10, 2);

			modelBuilder.Entity<Appointment>()
				.HasOne(appointment => appointment.Customer)
				.WithMany()
				.HasForeignKey(appointment => appointment.CustomerId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Appointment>()
				.HasOne(appointment => appointment.Service)
				.WithMany()
				.HasForeignKey(appointment => appointment.ServiceId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Appointment>()
				.HasOne(appointment => appointment.Stylist)
				.WithMany()
				.HasForeignKey(appointment => appointment.StylistId)
				.OnDelete(DeleteBehavior.Restrict);
		}
	}
}