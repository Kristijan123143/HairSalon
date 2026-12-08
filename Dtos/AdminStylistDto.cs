namespace HairSalon.Web.Dtos
{
	public class AdminStylistDto
	{
		public int StylistId { get; set; }

		public string FirstName { get; set; } = string.Empty;

		public string LastName { get; set; } = string.Empty;

		public string Email { get; set; } = string.Empty;

		public string? PhoneNumber { get; set; }

		public string Specialization { get; set; } = string.Empty;

		public int YearsOfExperience { get; set; }

		public bool IsAvailable { get; set; }

		public string Bio { get; set; } = string.Empty;
	}
}
