using HairSalon.Web.Data;
using HairSalon.Web.Dtos;
using Microsoft.EntityFrameworkCore;
using HairSalon.Web.Models;

namespace HairSalon.Web.Services
{
	public class ServiceCatalog
	{
		private readonly ApplicationDbContext _context;

		public ServiceCatalog(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<List<ServiceDto>> GetServicesAsync(string? search, string? category, CancellationToken cancellationToken = default)
		{
			var query = _context.Services.AsNoTracking().Where(service => service.IsActive);

			if (!string.IsNullOrWhiteSpace(search))
			{
				var searchTerm = search.Trim();

				query = query.Where(service => service.Name.Contains(searchTerm) || service.Description.Contains(searchTerm));
			}

			if (!string.IsNullOrWhiteSpace(category))
			{
				var selectedCategory = category.Trim();

				query = query.Where(service => service.Category == selectedCategory);
			}

			return await query.OrderBy(service => service.Name).Select(service => new ServiceDto
			{
				ServiceId = service.ServiceId,
				Name = service.Name,
				Description = service.Description,
				Price = service.Price,
				DurationMinutes = service.DurationMinutes,
				Category = service.Category
			}).ToListAsync(cancellationToken);
		}

		public async Task<ServiceDto?> GetServiceAsync(int id, CancellationToken cancellationToken = default)
		{
			return await _context.Services.AsNoTracking().Where(service => service.ServiceId == id && service.IsActive)
					.Select(service => new ServiceDto
					{
						ServiceId = service.ServiceId,
						Name = service.Name,
						Description = service.Description,
						Price = service.Price,
						DurationMinutes = service.DurationMinutes,
						Category = service.Category
					})
					.FirstOrDefaultAsync(cancellationToken);
		}

		public async Task<ServiceDto> CreateServiceAsync(CreateServiceDto input, CancellationToken cancellationToken = default)
		{
			var service = new Service
			{
				Name = input.Name.Trim(),
				Description = input.Description?.Trim() ?? string.Empty,
				Price = input.Price,
				DurationMinutes = input.DurationMinutes,
				Category = input.Category.Trim(),
				IsActive = true
			};

			_context.Services.Add(service);

			await _context.SaveChangesAsync(cancellationToken);

			return new ServiceDto
			{
				ServiceId = service.ServiceId,
				Name = service.Name,
				Description = service.Description,
				Price = service.Price,
				DurationMinutes = service.DurationMinutes,
				Category = service.Category
			};
		}

		public async Task<bool> UpdateServiceAsync(int id, UpdateServiceDto input, CancellationToken cancellationToken = default)
		{
			var service = await _context.Services.FirstOrDefaultAsync(service => service.ServiceId == id && service.IsActive, cancellationToken);

			if(service == null)
			{
				return false;
			}

			service.Name = input.Name.Trim();
			service.Description = input.Description?.Trim() ?? string.Empty;
			service.Price = input.Price;
			service.DurationMinutes = input.DurationMinutes;
			service.Category = input.Category.Trim();

			await _context.SaveChangesAsync(cancellationToken);
			return true;
		}

		/// <summary>
		/// Deactivates the service instead of deleting it, preserving existing appointment references while preventing new bookings for the service.
		/// </summary>
		/// <param name="id"></param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<bool> DeleteServiceAsync(int id, CancellationToken cancellationToken = default)
		{
			var service = await _context.Services.FirstOrDefaultAsync(service => service.ServiceId == id && service.IsActive, cancellationToken);

			if(service == null)
			{
				return false;
			}

			service.IsActive = false;

			await _context.SaveChangesAsync(cancellationToken);

			return true;
		}
	}
}
