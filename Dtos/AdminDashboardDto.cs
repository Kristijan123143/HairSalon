namespace HairSalon.Web.Dtos
{
	public class AdminDashboardDto
	{
		public int AppointmentsToday { get; set; }

		public int UpcomingAppointments { get; set; }

		public int PendingAppointments { get; set; }

		public List<PopularServiceDto> PopularServices { get; set; } = new List<PopularServiceDto>();
	}
}
