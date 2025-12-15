using System.Net.Http.Json;
using Hrms.BlazorServer.Models.LeaveRequests;

namespace Hrms.BlazorServer.Services;

public class LeaveRequestService
{
    private readonly HttpClient _http;

    public LeaveRequestService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<LeaveRequestDto>> GetAllAsync()
        => await _http.GetFromJsonAsync<List<LeaveRequestDto>>("api/leaverequests")
           ?? new();

    public async Task<LeaveRequestDto?> GetAsync(int id)
        => await _http.GetFromJsonAsync<LeaveRequestDto>($"api/leaverequests/{id}");

    public async Task<bool> CreateAsync(CreateLeaveRequest model)
        => (await _http.PostAsJsonAsync("api/leaverequests", model)).IsSuccessStatusCode;

    public async Task<bool> UpdateStatusAsync(int id, UpdateLeaveStatusRequest model)
        => (await _http.PutAsJsonAsync($"api/leaverequests/{id}/status", model)).IsSuccessStatusCode;
}