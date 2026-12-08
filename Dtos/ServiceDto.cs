namespace HairSalon.Web.Dtos
{
	public class ServiceDto
	{
		public int ServiceId { get; set; }
		public string Name { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public decimal Price { get; set; }
		public int DurationMinutes { get; set; }
		public string Category { get; set; } = string.Empty;
	}
}
