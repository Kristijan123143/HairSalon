using HairSalon.Web.Models;
using HairSalon.Web.Data;
using HairSalon.Web.Dtos;
using Microsoft.EntityFrameworkCore;

namespace HairSalon.Web.Services
{
	public class StylistCatalog
	{
		private readonly ApplicationDbContext _context;

		public StylistCatalog(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<List<StylistDto>> GetStylistAsync(CancellationToken cancellationToken = default)
		{
			return await _context.Stylists.AsNoTracking().Where(stylist => stylist.IsAvailable).OrderBy(stylist => stylist.FirstName).ThenBy(stylist => stylist.LastName).Select(stylist => new StylistDto
			{
				StylistId = stylist.StylistId,
				FirstName = stylist.FirstName,
				LastName = stylist.LastName,
				Specialization = stylist.Specialization,
				YearsOfExperience = stylist.YearsOfExperience,
				Bio = stylist.Bio
			}).ToListAsync();
		}

		public async Task<StylistDto> CreateStylistAsync(CreateStylistDto input, CancellationToken cancellationToken = default)
		{
			var stylist = new Stylist
			{
				FirstName = input.FirstName.Trim(),
				LastName = input.LastName.Trim(),
				Email = input.Email.Trim(),
				PhoneNumber = input.PhoneNumber?.Trim(),
				Specialization = input.Specialization.Trim(),
				YearsOfExperience = input.YearsOfExperience,
				IsAvailable = input.IsAvailable,
				Bio = input.Bio?.Trim() ?? string.Empty
			};

			_context.Stylists.Add(stylist);

			await _context.SaveChangesAsync(cancellationToken);

			return new StylistDto
			{
				StylistId = stylist.StylistId,
				FirstName = stylist.FirstName,
				LastName = stylist.LastName,
				Specialization = stylist.Specialization,
				YearsOfExperience = stylist.YearsOfExperience,
				Bio = stylist.Bio
			};
		}

		/// <summary>
		/// Includes unavailable stylists so administrators can still edit their details and make them unavailable for booking.
		/// </summary>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<List<AdminStylistDto>> GetAdminStylistsAsync(CancellationToken cancellationToken = default)
		{
			return await _context.Stylists
				.AsNoTracking()
				.OrderBy(stylist => stylist.FirstName)
				.ThenBy(stylist => stylist.LastName)
				.Select(stylist => new AdminStylistDto
				{
					StylistId = stylist.StylistId,
					FirstName = stylist.FirstName,
					LastName = stylist.LastName,
					Email = stylist.Email,
					PhoneNumber = stylist.PhoneNumber,
					Specialization = stylist.Specialization,
					YearsOfExperience = stylist.YearsOfExperience,
					IsAvailable = stylist.IsAvailable,
					Bio = stylist.Bio
				})
				.ToListAsync(cancellationToken);
		}

		public async Task<AdminStylistDto?> GetAdminStylistAsync(int id, CancellationToken cancellationToken = default)
		{
			return await _context.Stylists
				.AsNoTracking()
				.Where(stylist => stylist.StylistId == id)
				.Select(stylist => new AdminStylistDto
				{
					StylistId = stylist.StylistId,
					FirstName = stylist.FirstName,
					LastName = stylist.LastName,
					Email = stylist.Email,
					PhoneNumber = stylist.PhoneNumber,
					Specialization = stylist.Specialization,
					YearsOfExperience = stylist.YearsOfExperience,
					IsAvailable = stylist.IsAvailable,
					Bio = stylist.Bio
				})
				.FirstOrDefaultAsync(cancellationToken);
		}

		public async Task<bool> UpdateStylistAsync(int id, UpdateStylistDto input,CancellationToken cancellationToken = default)
		{
			var stylist = await _context.Stylists.FirstOrDefaultAsync(
					stylist => stylist.StylistId == id,
					cancellationToken);

			if (stylist == null)
			{
				return false;
			}

			stylist.FirstName = input.FirstName.Trim();
			stylist.LastName = input.LastName.Trim();
			stylist.Email = input.Email.Trim();
			stylist.PhoneNumber = input.PhoneNumber?.Trim();
			stylist.Specialization = input.Specialization.Trim();
			stylist.YearsOfExperience = input.YearsOfExperience;
			stylist.IsAvailable = input.IsAvailable;
			stylist.Bio = input.Bio?.Trim() ?? string.Empty;

			await _context.SaveChangesAsync(cancellationToken);

			return true;
		}
	}
}
