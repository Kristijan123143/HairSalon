namespace HairSalon.Web.Dtos
{
	public class AppointmentApiResponse
	{
		public int StatusCode { get; set; }
		public int? AppointmentId { get; set; }
		public Dictionary<String, string[]> Errors { get; set; } = new Dictionary<string, string[]>();
	}
}
