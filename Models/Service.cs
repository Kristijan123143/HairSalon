using System.ComponentModel.DataAnnotations;

namespace HairSalon.Web.Models
{
	public class Service
	{
		public int ServiceId { get; set; }

		[Required]
		[StringLength(100)]
		public string Name { get; set; } = string.Empty;

		[StringLength(1000)]
		public string Description { get; set; } = string.Empty;

		[Range(typeof(decimal), "0", "10000")]
		public decimal Price { get; set; }

		[Range(1,480)]
		public int DurationMinutes { get; set; }

		[Required]
		[StringLength(50)]
		public string Category { get; set; } = string.Empty;

		public bool IsActive { get; set; } = true;
	}
}
