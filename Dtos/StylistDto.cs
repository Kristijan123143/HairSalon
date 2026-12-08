namespace HairSalon.Web.Dtos
{
	public class StylistDto
	{
		public int StylistId { get; set; }
		public string FirstName { get; set; } = string.Empty;
		public string LastName { get; set; } = string.Empty;

		public string Specialization { get; set; } = string.Empty;

		public int YearsOfExperience { get; set; }

		public string Bio { get; set; } = string.Empty;
	}
}
