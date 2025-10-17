using AdventureWorks.Enterprise.WebApp.Models.DTOs;
using System.Text.Json;
using System.Text;

namespace AdventureWorks.Enterprise.WebApp.Services
{
    public class RecursosHumanosService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "https://localhost:7159/api/RecursosHumanos";

        public RecursosHumanosService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Employees
        public async Task<List<EmployeeDto>> GetEmployeesAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/employees");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<EmployeeDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<EmployeeDto>();
        }

        public async Task<EmployeeDto?> GetEmployeeAsync(int id)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/employees/{id}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<EmployeeDto>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            return null;
        }

        public async Task<EmployeeDto?> CreateEmployeeAsync(CreateEmployeeDto employee)
        {
            var json = JsonSerializer.Serialize(employee);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/employees", content);
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<EmployeeDto>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            return null;
        }

        public async Task<bool> UpdateEmployeeAsync(int id, UpdateEmployeeDto employee)
        {
            var json = JsonSerializer.Serialize(employee);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_baseUrl}/employees/{id}", content);
            return response.IsSuccessStatusCode;
        }

        // Departments
        public async Task<List<DepartmentDto>> GetDepartmentsAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/departments");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<DepartmentDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<DepartmentDto>();
        }

        // Reports
        public async Task<List<TopEmployeeDto>> GetTopEmployeesAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/reports/top-employees");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            var apiResult = JsonSerializer.Deserialize<List<EmployeeReportDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<EmployeeReportDto>();
            
            // Mapear de EmployeeReportDto a TopEmployeeDto
            return apiResult.Select(e => new TopEmployeeDto
            {
                BusinessEntityID = e.BusinessEntityID,
                EmployeeName = e.FullName, // Esto será el LoginID desde la API
                JobTitle = e.JobTitle,
                DepartmentName = e.DepartmentName,
                StartDate = e.StartDate,
                DaysInDepartment = e.DaysInDepartment
            }).ToList();
        }

        private class EmployeeReportDto
        {
            public int BusinessEntityID { get; set; }
            public string FullName { get; set; } = string.Empty;
            public string JobTitle { get; set; } = string.Empty;
            public string DepartmentName { get; set; } = string.Empty;
            public DateTime StartDate { get; set; }
            public int DaysInDepartment { get; set; }
        }
    }
}