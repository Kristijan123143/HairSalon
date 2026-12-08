using HairSalon.Web.Models;

namespace HairSalon.Web.Dtos
{
	public class AdminAppointmentDto
	{
		public int AppointmentId { get; set; }
		public DateOnly AppointmentDate { get; set; }
		public TimeOnly StartTime { get; set; }
		public TimeOnly EndTime { get; set; }

		public string CustomerEmail { get; set; } = string.Empty;
		public string ServiceName { get; set; } = string.Empty;
		public string StylistName { get; set; } = string.Empty;

		public AppointmentStatus Status { get; set; }
		public string Notes { get; set; } = string.Empty;
	}
}
