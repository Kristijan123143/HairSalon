using HairSalon.Web.Models;

namespace HairSalon.Web.Dtos
{
	public class AppointmentDto
	{
		public int AppointmentId { get; set; }
		public DateOnly AppointmentDate { get; set; }
		public TimeOnly StartTime { get; set; }
		public TimeOnly EndTime { get; set; }
		public int ServiceId { get; set; }
		public string ServiceName { get; set; } = string.Empty;
		public int StylistId { get; set; }
		public string StylistName { get; set;} = string.Empty;
		public AppointmentStatus Status { get; set; }
		public string Notes { get; set; } = string.Empty;

	}
}
