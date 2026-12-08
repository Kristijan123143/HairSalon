using HairSalon.Web.Dtos;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Net.Http.Json;

namespace HairSalon.Web.Clients
{
	//Uses HttpClient for public reads and JS for authenticated requests,
	//allowing the browser to include the current user's sign-in cookie.
	public class StylistApiClient
	{
		private readonly HttpClient _httpClient;
		private readonly IJSRuntime _jsRuntime;

		public StylistApiClient(HttpClient httpClient, NavigationManager navigationManager,IJSRuntime jsRuntime)
		{
			_httpClient = httpClient;
			_httpClient.BaseAddress = new Uri(navigationManager.BaseUri);
			_jsRuntime = jsRuntime;
		}

		public async Task<List<StylistDto>> GetStylistsAsync(CancellationToken cancellationToken = default)
		{
			var stylists = await _httpClient.GetFromJsonAsync<List<StylistDto>>("api/stylists", cancellationToken);

			return stylists ?? new List<StylistDto>();
		}

		public async Task<int> CreateStylistAsync(CreateStylistDto input,string formId)
		{
			await using var module = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/stylistsApi.js");

			return await module.InvokeAsync<int>("createStylist", input, formId);
		}

		public async Task<AdminStylistListResponse> GetAdminStylistsAsync()
		{
			await using var module = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/stylistsApi.js");

			return await module.InvokeAsync<AdminStylistListResponse>("getAdminStylists");
		}

		public async Task<AdminStylistResponse> GetAdminStylistAsync(int id)
		{
			await using var module = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/stylistsApi.js");

			return await module.InvokeAsync<AdminStylistResponse>("getAdminStylist", id);
		}

		public async Task<int> UpdateStylistAsync(int id, UpdateStylistDto input,string formId)
		{
			await using var module = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/stylistsApi.js");

			return await module.InvokeAsync<int>("updateStylist", id, input, formId);
		}
	}
}
