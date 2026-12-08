using HairSalon.Web.Dtos;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.JSInterop;
using Microsoft.SqlServer.Server;
using System.Net.Http.Json;
using System.Net;

namespace HairSalon.Web.Clients
{
	public class ServiceApiClient
	{
		private readonly HttpClient _httpClient;
		private readonly IJSRuntime _jsruntime;
		public ServiceApiClient(HttpClient httpClient, NavigationManager navigationManager, IJSRuntime jSRuntime)
		{
			_httpClient = httpClient;
			_httpClient.BaseAddress = new Uri(navigationManager.BaseUri);
			_jsruntime = jSRuntime;
		}

		public async Task<List<ServiceDto>> GetServicesAsync(string? search = null, string? category = null, CancellationToken cancellationToken = default)
		{
			var url = "api/services";

			if (!string.IsNullOrWhiteSpace(search))
			{
				url = QueryHelpers.AddQueryString(url, "search", search.Trim());
			}

			if (!string.IsNullOrWhiteSpace(category))
			{
				url = QueryHelpers.AddQueryString(url, "category", category.Trim());
			}

			var services = await _httpClient.GetFromJsonAsync<List<ServiceDto>>(url, cancellationToken);

			return services ?? new List<ServiceDto>();
		}

		public async Task<int> CreateServiceAsync(CreateServiceDto input, string formId)
		{
			await using var module = await _jsruntime.InvokeAsync<IJSObjectReference>("import", "./js/servicesApi.js");
			return await module.InvokeAsync<int>("createService", input, formId);
		}

		public async Task<ServiceDto?> GetServiceAsync(int id, CancellationToken cancellationToken = default)
		{
			using var response = await _httpClient.GetAsync($"api/services/{id}", cancellationToken);
			if(response.StatusCode == HttpStatusCode.NotFound)
			{
				return null;
			}

			response.EnsureSuccessStatusCode();

			return await response.Content.ReadFromJsonAsync<ServiceDto>(cancellationToken: cancellationToken);
		}

		public async Task<int> UpdateServiceAsync(int id, UpdateServiceDto input, string formId)
		{
			await using var module = await _jsruntime.InvokeAsync<IJSObjectReference>("import", "./js/servicesApi.js");

			return await module.InvokeAsync<int>("updateService", id, input, formId);
		}

		public async Task<int> DeleteServiceAsync(int id, string formId)
		{
			await using var module = await _jsruntime.InvokeAsync<IJSObjectReference>("import", "./js/servicesApi.js");

			return await module.InvokeAsync<int>("deleteService", id, formId);
		}
	}
}
