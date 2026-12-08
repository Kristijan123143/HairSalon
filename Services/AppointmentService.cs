using HairSalon.Web.Data;
using HairSalon.Web.Models;
using Microsoft.EntityFrameworkCore;
using HairSalon.Web.Dtos;
using System.Data;

namespace HairSalon.Web.Services
{
	public class AppointmentService
	{
		private readonly ApplicationDbContext _context;

		public AppointmentService(ApplicationDbContext context)
		{
			_context = context;
		}

		/// <summary>
		/// Checks that the stylist is available for booking and has no non-cancelled appointments overlapping the time.
		/// </summary>
		/// <param name="stylistId"></param>
		/// <param name="date"></param>
		/// <param name="startTime"></param>
		/// <param name="endTime"></param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<bool> IsStylistAvailableAsync(int stylistId, DateOnly date, TimeOnly startTime, TimeOnly endTime, CancellationToken cancellationToken = default)
		{
			if(endTime <= startTime)
			{
				return false;
			}

			bool stylistIsAvailable = await _context.Stylists.AnyAsync(stylist => stylist.StylistId == stylistId && stylist.IsAvailable, cancellationToken);

			if (!stylistIsAvailable)
			{
				return false;
			}

			//Strict comparisons allow one appointment to start exactly when another ends.
			//Cancelled appontments do not block the time slot. 
			bool hasOverLappingAppointment = await _context.Appointments.AnyAsync(appointment => appointment.StylistId == stylistId && appointment.AppointmentDate == date && appointment.Status != AppointmentStatus.Cancelled && appointment.StartTime < endTime && appointment.EndTime > startTime, cancellationToken);
			
			return !hasOverLappingAppointment;
		}

		/// <summary>
		/// Checks the booking rules, calculates the end time from the service duration and saves an available appointment with pending status. 
		/// </summary>
		/// <param name="input"></param>
		/// <param name="customerId"></param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<CreateAppointmentResult> CreateAppointmentAsync(CreateAppointmentDto input, string customerId, CancellationToken cancellationToken = default)
		{
			if (string.IsNullOrWhiteSpace(customerId))
			{
				return new CreateAppointmentResult
				{
					ErrorMessage = "You must be signed in to book an appointment. "
				};
			}

			if(!input.AppointmentDate.HasValue || !input.StartTime.HasValue)
			{
				return new CreateAppointmentResult
				{
					ErrorMessage = "Please select a date and start time."
				};
			}

			DateOnly date = input.AppointmentDate.Value;
			TimeOnly startTime = input.StartTime.Value;

			if(date.ToDateTime(startTime) <= DateTime.Now)
			{
				return new CreateAppointmentResult
				{
					ErrorMessage = "Please select a date and time in the future."
				};
			}
			
			//Keeps the availability check and insertion in a serializable transaction to protect against conflicting bookings submitted concurrently.
			await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

			var service = await _context.Services.AsNoTracking().FirstOrDefaultAsync(service => service.ServiceId == input.ServiceId && service.IsActive,cancellationToken);

			if (service is null)
			{
				return new CreateAppointmentResult
				{
					ErrorMessage = "The selected service is no longer available."
				};
			}

			TimeOnly endTime = startTime.AddMinutes(service.DurationMinutes);

			if (endTime <= startTime)
			{
				return new CreateAppointmentResult
				{
					ErrorMessage = "The appointment must finish on the same day."
				};
			}

			bool stylistIsAvailable = await IsStylistAvailableAsync(input.StylistId, date, startTime, endTime, cancellationToken);

			if (!stylistIsAvailable)
			{
				return new CreateAppointmentResult
				{
					ErrorMessage = "The stylist is unavailable at the selected time."
				};
			}

			var appointment = new Appointment
			{
				AppointmentDate = date,
				StartTime = startTime,
				EndTime = endTime,
				CustomerId = customerId,
				ServiceId = input.ServiceId,
				StylistId = input.StylistId,
				Status = AppointmentStatus.Pending,
				Notes = input.Notes?.Trim() ?? string.Empty
			};

			_context.Appointments.Add(appointment);
			await _context.SaveChangesAsync(cancellationToken);
			await transaction.CommitAsync(cancellationToken);

			return new CreateAppointmentResult
			{
				AppointmentId = appointment.AppointmentId
			};
		}

		/// <summary>
		/// Returns only the specified customer's appointments, ordered by date and time.
		/// Projects the result into DTOs for the customer-facing view.
		/// </summary>
		/// <param name="customerId"></param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<List<AppointmentDto>> GetCustomerAppointmentsAsync(string customerId, CancellationToken cancellationToken = default)
		{
			return await _context.Appointments.AsNoTracking().Where(appointment => appointment.CustomerId == customerId).OrderBy(appointment => appointment.AppointmentDate)
						.ThenBy(appointment => appointment.StartTime)
						.Select(appointment => new AppointmentDto
			{
				AppointmentId = appointment.AppointmentId,
				AppointmentDate = appointment.AppointmentDate,
				StartTime = appointment.StartTime,
				EndTime = appointment.EndTime,
				ServiceId = appointment.ServiceId,
				ServiceName = appointment.Service.Name,
				StylistId = appointment.StylistId,
				StylistName = appointment.Stylist.FirstName + " " +
							  appointment.Stylist.LastName,
				Status = appointment.Status,
				Notes = appointment.Notes
			}).ToListAsync(cancellationToken);

		}

		/// <summary>
		/// Cancels the customer's own upcoming Pending or Confirmed appointment.
		/// Keeps the record for booking and accepts repeated cancellation requests.
		/// </summary>
		/// <param name="appointmentId"></param>
		/// <param name="customerId"></param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<CancelAppointmentResult> CancelAppointmentAsync(int appointmentId, string customerId, CancellationToken cancellationToken = default)
		{
			await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

			var appointment = await _context.Appointments
				.FirstOrDefaultAsync
				(
					appointment => appointment.AppointmentId == appointmentId && appointment.CustomerId == customerId,cancellationToken
				);

			if (appointment is null)
			{
				return new CancelAppointmentResult
				{
					NotFound = true
				};
			}

			if (appointment.Status == AppointmentStatus.Cancelled)
			{
				return new CancelAppointmentResult();
			}

			if (appointment.Status != AppointmentStatus.Pending && appointment.Status != AppointmentStatus.Confirmed)
			{
				return new CancelAppointmentResult
				{
					ErrorMessage = "Only pending or confirmed appointments can be cancelled."
				};
			}

			DateTime appointmentStart = appointment.AppointmentDate.ToDateTime(appointment.StartTime);

			if (appointmentStart <= DateTime.Now)
			{
				return new CancelAppointmentResult
				{
					ErrorMessage = "Only upcoming appointments can be cancelled."
				};
			}

			appointment.Status = AppointmentStatus.Cancelled;

			await _context.SaveChangesAsync(cancellationToken);
			await transaction.CommitAsync(cancellationToken);

			return new CancelAppointmentResult();
		}

		public async Task<List<AdminAppointmentDto>> GetAdminAppointmentsAsync(CancellationToken cancellationToken = default)
		{
			return await _context.Appointments.AsNoTracking().OrderBy(appointment => appointment.AppointmentDate).ThenBy(appointment => appointment.StartTime)
				.Select(appointment => new AdminAppointmentDto
				{
					AppointmentId = appointment.AppointmentId,
					AppointmentDate = appointment.AppointmentDate,
					StartTime = appointment.StartTime,
					EndTime = appointment.EndTime,

					CustomerEmail = appointment.Customer.Email ?? string.Empty,
					ServiceName = appointment.Service.Name,

					StylistName = appointment.Stylist.FirstName + " " + appointment.Stylist.LastName,

					Status = appointment.Status,
					Notes = appointment.Notes
				})
				.ToListAsync(cancellationToken);
		}

		/// <summary>
		/// Applies the allowed status changes and prevents reopening terminal appointments. 
		/// Completed status is onlt allowed after the appointment's end time. 
		/// </summary>
		/// <param name="appointmentId"></param>
		/// <param name="input"></param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<UpdateAppointmentStatusResult> UpdateAppointmentStatusAsync(int appointmentId, UpdateAppointmentStatusDto input, CancellationToken cancellationToken = default)
		{
			if (!input.Status.HasValue)
			{
				return new UpdateAppointmentStatusResult
				{
					ErrorMessage = "Please select a status."
				};
			}

			AppointmentStatus newStatus = input.Status.Value;

			if (newStatus != AppointmentStatus.Confirmed && newStatus != AppointmentStatus.Completed && newStatus != AppointmentStatus.Cancelled)
			{
				return new UpdateAppointmentStatusResult
				{
					ErrorMessage = "Select Confirmed, Completed, or Cancelled."
				};
			}

			await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

			var appointment = await _context.Appointments.FirstOrDefaultAsync(appointment => appointment.AppointmentId == appointmentId, cancellationToken);

			if (appointment is null)
			{
				return new UpdateAppointmentStatusResult
				{
					NotFound = true
				};
			}

			if (appointment.Status == newStatus)
			{
				return new UpdateAppointmentStatusResult();
			}

			if (appointment.Status != AppointmentStatus.Pending && appointment.Status != AppointmentStatus.Confirmed)
			{
				return new UpdateAppointmentStatusResult
				{
					ErrorMessage = "Completed or cancelled appointments cannot be changed."
				};
			}

			DateTime appointmentEnd = appointment.AppointmentDate.ToDateTime(appointment.EndTime);

			if (newStatus == AppointmentStatus.Completed && appointmentEnd > DateTime.Now)
			{
				return new UpdateAppointmentStatusResult
				{
					ErrorMessage = "An appointment can only be completed after its end time."
				};
			}

			appointment.Status = newStatus;

			await _context.SaveChangesAsync(cancellationToken);
			await transaction.CommitAsync(cancellationToken);

			return new UpdateAppointmentStatusResult();
		}

		/// <summary>
		/// Calculates today's non-cancelled bookings, upcoming active bookings, pending bookings across all dates, and the five most booked services.
		/// </summary>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<AdminDashboardDto> GetAdminDashboardAsync(CancellationToken cancellationToken = default)
		{
			DateTime now = DateTime.Now;
			DateOnly today = DateOnly.FromDateTime(now);
			TimeOnly currentTime = TimeOnly.FromDateTime(now);

			var appointments = _context.Appointments.AsNoTracking();

			var dashboard = new AdminDashboardDto();

			dashboard.AppointmentsToday = await appointments
				.CountAsync(appointment => appointment.AppointmentDate == today && appointment.Status != AppointmentStatus.Cancelled, cancellationToken);

			dashboard.UpcomingAppointments = await appointments
				.CountAsync(appointment => (appointment.Status == AppointmentStatus.Pending || appointment.Status == AppointmentStatus.Confirmed) &&
					(appointment.AppointmentDate > today || (appointment.AppointmentDate == today && appointment.StartTime > currentTime)), cancellationToken);

			dashboard.PendingAppointments = await appointments.CountAsync(appointment => appointment.Status == AppointmentStatus.Pending, cancellationToken);

			//Excludes cancelled bookings and groups the remaining bookings by service.
			//Uses service name and ID to give tied booking counts a consistent order. 
			dashboard.PopularServices = await appointments.Where(appointment => appointment.Status != AppointmentStatus.Cancelled)
				.GroupBy(appointment => new
				{
					appointment.ServiceId,
					ServiceName = appointment.Service.Name
				}).Select(group => new PopularServiceDto
				{
					ServiceId = group.Key.ServiceId,
					ServiceName = group.Key.ServiceName,
					BookingCount = group.Count()
				}).OrderByDescending(service => service.BookingCount).
				ThenBy(service => service.ServiceName).ThenBy(service => service.ServiceId).Take(5).ToListAsync(cancellationToken);

			return dashboard;
		}
	}
}
