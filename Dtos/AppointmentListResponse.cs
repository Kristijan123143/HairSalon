namespace HairSalon.Web.Dtos
{
	public class AppointmentListResponse
	{
		public int StatusCode { get; set; }

		public List<AppointmentDto> Appointments { get; set; } = new List<AppointmentDto>();
	}
}
