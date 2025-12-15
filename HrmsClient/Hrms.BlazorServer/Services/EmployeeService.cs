using System.Net.Http.Json;
using Hrms.BlazorServer.Models.Employees;

namespace Hrms.BlazorServer.Services;

public class EmployeeService
{
    private readonly HttpClient _http;

    public EmployeeService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<EmployeeDto>> GetAllAsync()
        => await _http.GetFromJsonAsync<List<EmployeeDto>>("api/employees")
           ?? new List<EmployeeDto>();
    
    
    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<EmployeeDto>($"api/employees/{id}");
        }
        catch
        {
            return null;
        }
    }


    public async Task<EmployeeDto?> GetAsync(int id)
        => await _http.GetFromJsonAsync<EmployeeDto>($"api/employees/{id}");

    public async Task<bool> CreateAsync(CreateEmployeeRequest req)
        => (await _http.PostAsJsonAsync("api/employees", req)).IsSuccessStatusCode;

    public async Task<bool> UpdateAsync(int id, UpdateEmployeeRequest req)
        => (await _http.PutAsJsonAsync($"api/employees/{id}", req)).IsSuccessStatusCode;

    public async Task<bool> DeleteAsync(int id)
        => (await _http.DeleteAsync($"api/employees/{id}")).IsSuccessStatusCode;
}