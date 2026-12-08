using System.ComponentModel.DataAnnotations;

namespace HairSalon.Web.Dtos
{
	public class CreateAppointmentDto
	{
		[Required(ErrorMessage ="Please select a date.")]
		public DateOnly? AppointmentDate {  get; set; }

		[Required(ErrorMessage ="Please select a start time.")]
		public TimeOnly? StartTime { get; set; }

		[Range(1, int.MaxValue, ErrorMessage ="Please select a service")]
		public int ServiceId { get; set; }

		[Range(1, int.MaxValue, ErrorMessage = "Please select a stylist.")]
		public int StylistId { get; set; }

		[StringLength(1000)]
		public string? Notes { get; set; }
	}
}
