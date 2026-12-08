using HairSalon.Web.Dtos;
using HairSalon.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HairSalon.Web.Controllers
{
	[ApiController]
	[Route("api/stylists")]
	public class StylistController : ControllerBase
	{
		private readonly StylistCatalog _stylistCatalog;

		public StylistController(StylistCatalog stylistCatalog)
		{
			_stylistCatalog = stylistCatalog;
		}

		[HttpGet]
		[AllowAnonymous]
		public async Task<ActionResult<List<StylistDto>>> GetStylistAsync(CancellationToken cancellationToken = default)
		{
			var stylist = await _stylistCatalog.GetStylistAsync(cancellationToken);

			return Ok(stylist);
		}

		[HttpPost]
		[Authorize(Roles = "Admin")]
		[ValidateAntiForgeryToken]
		public async Task<ActionResult<StylistDto>> CreateStylistAsync([FromBody] CreateStylistDto input, CancellationToken cancellationToken = default)
		{
			var stylist = await _stylistCatalog.CreateStylistAsync(input, cancellationToken);

			return StatusCode(StatusCodes.Status201Created, stylist);
		}

		[HttpGet("admin")]
		[Authorize(Roles = "Admin")]
		[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
		public async Task<ActionResult<List<AdminStylistDto>>> GetAdminStylistsAsync(CancellationToken cancellationToken = default)
		{
			var stylists = await _stylistCatalog.GetAdminStylistsAsync(cancellationToken);

			return Ok(stylists);
		}

		[HttpGet("admin/{id:int}")]
		[Authorize(Roles = "Admin")]
		[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
		public async Task<ActionResult<AdminStylistDto>> GetAdminStylistAsync(int id,CancellationToken cancellationToken = default)
		{
			var stylist = await _stylistCatalog.GetAdminStylistAsync(id, cancellationToken);

			if (stylist == null)
			{
				return NotFound();
			}

			return Ok(stylist);
		}

		[HttpPut("{id:int}")]
		[Authorize(Roles = "Admin")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> UpdateStylistAsync(int id,[FromBody] UpdateStylistDto input,CancellationToken cancellationToken = default)
		{
			bool updated = await _stylistCatalog.UpdateStylistAsync(id, input, cancellationToken);

			if (!updated)
			{
				return NotFound();
			}

			return NoContent();
		}
	}
}
