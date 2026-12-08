namespace HairSalon.Web.Dtos
{
	public class AdminStylistListResponse
	{
		public int StatusCode { get; set; }
		public List<AdminStylistDto> Stylists { get; set; } = new List<AdminStylistDto>();
	}
}
