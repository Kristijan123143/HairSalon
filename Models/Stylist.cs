using System.ComponentModel.DataAnnotations;

namespace HairSalon.Web.Models
{
	public class Stylist
	{
		public int StylistId { get; set; }

		[Required]
		[StringLength(50)]
		public string FirstName { get; set; } = string.Empty;

		[Required]
		[StringLength(50)]
		public string LastName { get; set; } = string.Empty;

		[Required]
		[EmailAddress]
		[StringLength(150)]
		public string Email { get; set; } = string.Empty;

		[Phone]
		[StringLength(30)]
		public string? PhoneNumber { get; set; } 

		[Required]
		[StringLength(100)]
		public string Specialization { get; set; } = string.Empty;

		[Range(0,80)]
		public int YearsOfExperience { get; set; }

		public bool IsAvailable { get; set; } = true;

		[StringLength(2000)]
		public string Bio { get; set; } = string.Empty;
	}
}
