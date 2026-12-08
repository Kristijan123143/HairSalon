using System.ComponentModel.DataAnnotations;

namespace HairSalon.Web.Dtos
{
	public class UpdateServiceDto
	{
		[Required]
		[StringLength(100)]
		public string Name { get; set; } = string.Empty;

		[StringLength(1000)]
		public string? Description { get; set; }

		[Range(typeof(decimal), "0", "10000")]
		public decimal Price { get; set; }

		[Range(1, 480)]
		public int DurationMinutes { get; set; }

		[Required]
		[StringLength(50)]
		public string Category { get; set; } = string.Empty;
	}
}
