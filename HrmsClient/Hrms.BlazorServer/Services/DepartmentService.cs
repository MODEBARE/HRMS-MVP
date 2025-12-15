using System.Net.Http.Json;
using Hrms.BlazorServer.Models.Departments;

namespace Hrms.BlazorServer.Services;

public class DepartmentService
{
    private readonly HttpClient _http;

    public DepartmentService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<DepartmentDto>> GetAllAsync()
    {
        return await _http.GetFromJsonAsync<List<DepartmentDto>>("api/departments")
               ?? new List<DepartmentDto>();
    }

    public async Task<DepartmentDto?> GetAsync(int id)
    {
        return await _http.GetFromJsonAsync<DepartmentDto>($"api/departments/{id}");
    }

    public async Task<bool> CreateAsync(CreateDepartmentRequest req)
    {
        var res = await _http.PostAsJsonAsync("api/departments", req);
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(int id, UpdateDepartmentRequest req)
    {
        var res = await _http.PutAsJsonAsync($"api/departments/{id}", req);
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.DeleteAsync($"api/departments/{id}");
        return res.IsSuccessStatusCode;
    }
}