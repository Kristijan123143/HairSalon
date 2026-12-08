using HairSalon.Web.Data;
using HairSalon.Web.Dtos;
using HairSalon.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;


namespace HairSalon.Web.Controllers
{
	[ApiController]
	[Route("api/appointments")]
	[Authorize]
	public class AppointmentsController : ControllerBase
	{
		private readonly AppointmentService _appointmentService;
		private readonly UserManager<ApplicationUser> _userManager;

		public AppointmentsController(AppointmentService appointmentService, UserManager<ApplicationUser> userManager)
		{
			_userManager = userManager;
			_appointmentService = appointmentService;
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CreateAppointmentAsync([FromBody] CreateAppointmentDto input,CancellationToken cancellationToken = default)
		{
			//Gets the customers identidy from the authenticated user rather than accepting a customer ID supplied by the browser.
			var user = await _userManager.GetUserAsync(User);

			if (user is null)
			{
				return Unauthorized();
			}

			var result = await _appointmentService.CreateAppointmentAsync(input, user.Id, cancellationToken);

			if (result.ErrorMessage is not null)
			{
				ModelState.AddModelError(string.Empty, result.ErrorMessage);

				return ValidationProblem(ModelState);
			}

			return StatusCode(StatusCodes.Status201Created,new { appointmentId = result.AppointmentId });
		}

		[HttpGet("mine")]
		[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
		public async Task<ActionResult<List<AppointmentDto>>> GetMyAppointmentsAsync(CancellationToken cancellationToken = default)
		{
			var user = await _userManager.GetUserAsync(User);

			if (user is null)
			{
				return Unauthorized();
			}

			var appointments = await _appointmentService.GetCustomerAppointmentsAsync(user.Id, cancellationToken);

			return Ok(appointments);
		}

		[HttpPut("{id:int}/cancel")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CancelAppointmentAsync(int id, CancellationToken cancellationToken = default)
		{
			var user = await _userManager.GetUserAsync(User);

			if (user is null)
			{
				return Unauthorized();
			}

			var result = await _appointmentService.CancelAppointmentAsync(id, user.Id, cancellationToken);

			if (result.NotFound)
			{
				return NotFound();
			}

			if (result.ErrorMessage is not null)
			{
				ModelState.AddModelError(string.Empty, result.ErrorMessage);

				return ValidationProblem(ModelState);
			}

			return NoContent();
		}

		[HttpGet("admin")]
		[Authorize(Roles = "Admin")]
		[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
		public async Task<ActionResult<List<AdminAppointmentDto>>>GetAdminAppointmentsAsync(CancellationToken cancellationToken = default)
		{
			var appointments = await _appointmentService.GetAdminAppointmentsAsync(cancellationToken);

			return Ok(appointments);
		}

		[HttpPut("{id:int}/status")]
		[Authorize(Roles = "Admin")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> UpdateAppointmentStatusAsync(int id, [FromBody] UpdateAppointmentStatusDto input, CancellationToken cancellationToken = default)
		{
			var result = await _appointmentService.UpdateAppointmentStatusAsync(id, input, cancellationToken);

			if (result.NotFound)
			{
				return NotFound();
			}

			if (result.ErrorMessage is not null)
			{
				ModelState.AddModelError(string.Empty, result.ErrorMessage);

				return ValidationProblem(ModelState);
			}

			return NoContent();
		}

		[HttpGet("admin/dashboard")]
		[Authorize(Roles = "Admin")]
		[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
		public async Task<ActionResult<AdminDashboardDto>> GetAdminDashboardAsync(CancellationToken cancellationToken = default)
		{
			var dashboard = await _appointmentService.GetAdminDashboardAsync(cancellationToken);
			
			return Ok(dashboard);
		}
	}
}

