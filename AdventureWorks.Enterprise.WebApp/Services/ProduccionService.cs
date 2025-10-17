using AdventureWorks.Enterprise.WebApp.Models.DTOs;
using System.Text.Json;
using System.Text;

namespace AdventureWorks.Enterprise.WebApp.Services
{
    public class ProduccionService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "https://localhost:7159/api/Produccion";

        public ProduccionService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Products
        public async Task<List<ProductDto>> GetProductsAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/products");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ProductDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<ProductDto>();
        }

        public async Task<ProductDto?> GetProductAsync(int id)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/products/{id}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<ProductDto>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            return null;
        }

        public async Task<ProductDto?> CreateProductAsync(CreateProductDto product)
        {
            var json = JsonSerializer.Serialize(product);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/products", content);
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<ProductDto>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            return null;
        }

        public async Task<bool> UpdateProductAsync(int id, UpdateProductDto product)
        {
            var json = JsonSerializer.Serialize(product);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_baseUrl}/products/{id}", content);
            return response.IsSuccessStatusCode;
        }

        // Product Inventory
        public async Task<List<ProductInventoryDto>> GetProductInventoryAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/product-inventory");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ProductInventoryDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<ProductInventoryDto>();
        }

        public async Task<ProductInventoryDto?> CreateProductInventoryAsync(CreateProductInventoryDto inventory)
        {
            var json = JsonSerializer.Serialize(inventory);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/product-inventory", content);
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<ProductInventoryDto>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            return null;
        }

        public async Task<bool> UpdateProductInventoryAsync(int productId, short locationId, UpdateProductInventoryDto inventory)
        {
            var json = JsonSerializer.Serialize(inventory);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_baseUrl}/product-inventory/{productId}/{locationId}", content);
            return response.IsSuccessStatusCode;
        }

        // Work Orders
        public async Task<List<WorkOrderDto>> GetWorkOrdersAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/work-orders");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<WorkOrderDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<WorkOrderDto>();
        }

        public async Task<WorkOrderDto?> CreateWorkOrderAsync(CreateWorkOrderDto workOrder)
        {
            var json = JsonSerializer.Serialize(workOrder);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/work-orders", content);
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<WorkOrderDto>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            return null;
        }

        public async Task<bool> UpdateWorkOrderAsync(int id, UpdateWorkOrderDto workOrder)
        {
            var json = JsonSerializer.Serialize(workOrder);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_baseUrl}/work-orders/{id}", content);
            return response.IsSuccessStatusCode;
        }

        // Reports
        public async Task<List<LowInventoryReportDto>> GetLowInventoryReportAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/reports/low-inventory");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<LowInventoryReportDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<LowInventoryReportDto>();
        }
    }
}