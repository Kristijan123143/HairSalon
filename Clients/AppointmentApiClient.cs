using HairSalon.Web.Dtos;
using Microsoft.JSInterop;

namespace HairSalon.Web.Clients
{
	public class AppointmentApiClient
	{
		private readonly IJSRuntime _jsRuntime;

		public AppointmentApiClient(IJSRuntime jsRuntime)
		{
			_jsRuntime = jsRuntime;
		}

		public async Task<AppointmentApiResponse> CreateAppointmentAsync(CreateAppointmentDto input, string formId)
		{
			await using var module = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/appointmentsApi.js");

			return await module.InvokeAsync<AppointmentApiResponse>("createAppointment", input, formId);
		}

		public async Task<AppointmentListResponse> GetMyAppointmentsAsync()
		{
			await using var module = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/appointmentsApi.js");

			return await module.InvokeAsync<AppointmentListResponse>("getMyAppointments");
		}

		public async Task<AppointmentApiResponse> CancelAppointmentAsync(int appointmentId, string formId)
		{
			await using var module =
				await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/appointmentsApi.js");

			return await module.InvokeAsync<AppointmentApiResponse>("cancelAppointment", appointmentId, formId);
		}

		public async Task<AdminAppointmentListResponse> GetAdminAppointmentsAsync()
		{
			await using var module = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/appointmentsApi.js");

			return await module.InvokeAsync<AdminAppointmentListResponse>("getAdminAppointments");
		}

		public async Task<AppointmentApiResponse> UpdateAppointmentStatusAsync(int appointmentId, UpdateAppointmentStatusDto input, string formId)
		{
			await using var module = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/appointmentsApi.js");

			return await module.InvokeAsync<AppointmentApiResponse>("updateAppointmentStatus", appointmentId, input, formId);
		}

		public async Task<AdminDashboardResponse> GetAdminDashboardAsync()
		{
			await using var module = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/appointmentsApi.js");

			return await module.InvokeAsync<AdminDashboardResponse>("getAdminDashboard");
		}
	}
}
