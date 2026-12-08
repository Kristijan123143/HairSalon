namespace HairSalon.Web.Dtos
{
	public class AdminAppointmentListResponse
	{
		public int StatusCode { get; set; }

		public List<AdminAppointmentDto> Appointments { get; set; } = new List<AdminAppointmentDto>();
	}
}
