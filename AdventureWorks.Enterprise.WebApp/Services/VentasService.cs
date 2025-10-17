using AdventureWorks.Enterprise.WebApp.Models.DTOs;
using System.Text.Json;
using System.Text;

namespace AdventureWorks.Enterprise.WebApp.Services
{
    public class VentasService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "https://localhost:7159/api/Ventas";

        public VentasService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Sales Orders
        public async Task<List<SalesOrderHeaderDto>> GetSalesOrdersAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/sales-orders");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<SalesOrderHeaderDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<SalesOrderHeaderDto>();
        }

        public async Task<SalesOrderHeaderDto?> GetSalesOrderAsync(int id)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/sales-orders/{id}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<SalesOrderHeaderDto>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            return null;
        }

        public async Task<SalesOrderHeaderDto?> CreateSalesOrderAsync(CreateSalesOrderHeaderDto salesOrder)
        {
            var json = JsonSerializer.Serialize(salesOrder);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/sales-orders", content);
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<SalesOrderHeaderDto>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            return null;
        }

        public async Task<bool> UpdateSalesOrderAsync(int id, UpdateSalesOrderHeaderDto salesOrder)
        {
            var json = JsonSerializer.Serialize(salesOrder);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_baseUrl}/sales-orders/{id}", content);
            return response.IsSuccessStatusCode;
        }

        // Customers
        public async Task<List<CustomerDto>> GetCustomersAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/customers");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<CustomerDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<CustomerDto>();
        }

        // Sales Persons
        public async Task<List<SalesPersonDto>> GetSalesPersonsAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/sales-persons");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<SalesPersonDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<SalesPersonDto>();
        }

        // Reports
        public async Task<List<TopProductDto>> GetTopProductsAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/reports/top-products");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<TopProductDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<TopProductDto>();
        }
    }
}