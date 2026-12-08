using System.ComponentModel.DataAnnotations;
using HairSalon.Web.Models;

namespace HairSalon.Web.Dtos
{
	public class UpdateAppointmentStatusDto
	{
		[Required(ErrorMessage = "Please select a status.")]
		[EnumDataType(typeof(AppointmentStatus), ErrorMessage = "Please select a valid status.")]
		public AppointmentStatus? Status { get; set; }
	}
}
