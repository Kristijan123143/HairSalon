using System.ComponentModel.DataAnnotations;
using HairSalon.Web.Data;

namespace HairSalon.Web.Models
{
	public class Appointment
	{
		public int AppointmentId { get; set; }

		public DateOnly AppointmentDate { get; set; }

		public TimeOnly StartTime { get; set; }

		public TimeOnly EndTime { get; set; }

		[Required]
		public string CustomerId { get; set; } = string.Empty;

		public ApplicationUser Customer { get; set; } = null!;

		[Range(1, int.MaxValue)]
		public int ServiceId { get; set; }

		public Service Service { get; set; } = null!;

		[Range(1, int.MaxValue)]
		public int StylistId { get; set; }

		public Stylist Stylist { get; set; } = null!;

		[EnumDataType(typeof(AppointmentStatus))]
		public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

		[StringLength(1000)]
		public string Notes { get; set; } = string.Empty;

	}
}
