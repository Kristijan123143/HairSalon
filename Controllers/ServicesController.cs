using HairSalon.Web.Dtos;
using HairSalon.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HairSalon.Web.Controllers
{
	[ApiController]
	[Route("api/services")]
	public class ServicesController : ControllerBase
	{
		private readonly ServiceCatalog _serviceCatalog;

		public ServicesController(ServiceCatalog serviceCatalog)
		{
			_serviceCatalog = serviceCatalog;
		}

		[HttpGet]
		[AllowAnonymous]
		public async Task<ActionResult<List<ServiceDto>>> GetServicesAsync([FromQuery] string? search, [FromQuery] string? category, CancellationToken cancellationToken = default)
		{
			var services = await _serviceCatalog.GetServicesAsync(search, category, cancellationToken);
			return Ok(services);
		}

		[HttpGet("{id:int}")]
		[AllowAnonymous]
		public async Task<ActionResult<ServiceDto>> GetServiceAsync(int id, CancellationToken cancellationToken = default)
		{
			var service = await _serviceCatalog.GetServiceAsync(id, cancellationToken);
			if(service == null)
			{
				return NotFound();
			}
			return Ok(service);
		}

		[HttpPost]
		[Authorize(Roles = "Admin")]
		[ValidateAntiForgeryToken]
		public async Task<ActionResult<ServiceDto>> CreateServiceAsync([FromBody] CreateServiceDto input, CancellationToken cancellationToken = default)
		{
			var service = await _serviceCatalog.CreateServiceAsync(input, cancellationToken);
			return StatusCode(StatusCodes.Status201Created, service);
		}

		[HttpPut("{id:int}")]
		[Authorize(Roles = "Admin")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> UpdateServicesAsync(int id, [FromBody] UpdateServiceDto input, CancellationToken cancellationToken = default)
		{
			bool updated = await _serviceCatalog.UpdateServiceAsync(id, input, cancellationToken);
			if (!updated)
			{
				return NotFound();
			}
			return NoContent();
		}

		[HttpDelete("{id:int}")]
		[Authorize(Roles = "Admin")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteServiceAsync(int id, CancellationToken cancellationToken = default)
		{
			bool deleted = await _serviceCatalog.DeleteServiceAsync(id, cancellationToken);

			if (!deleted)
			{
				return NotFound();
			}

			return NoContent();
		}
	}
}
