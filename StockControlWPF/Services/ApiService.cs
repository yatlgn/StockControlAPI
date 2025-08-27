using StockControlWPF.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace StockControlWPF.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService(string baseUrl = "https://localhost:7219/")
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            _httpClient = new HttpClient(handler) { BaseAddress = new Uri(baseUrl) };
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<Category>>("api/Categories");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetCategoriesAsync error: {ex.Message}");
                throw;
            }
        }

        public async Task<Category> AddCategoryAsync(Category category)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Categories", category);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Category>();
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Categories/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<Item>> GetItemsAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<Item>>("api/Items");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetItemsAsync error: {ex.Message}");
                throw;
            }
        }

        public async Task<Item> AddItemAsync(Item item)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Items", item);

            if (!response.IsSuccessStatusCode)
            {
                // Hata detayını al
                var errorContent = await response.Content.ReadAsStringAsync();
                // Detayı görebilmek için hata fırlatabilir ya da loglayabilirsin
                throw new HttpRequestException($"Failed to add item. Status code: {response.StatusCode}. Response: {errorContent}");
            }

            return await response.Content.ReadFromJsonAsync<Item>();
        }


        public async Task<bool> DeleteItemAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Items/{id}");
            return response.IsSuccessStatusCode;
        }
        public async Task<bool> UpdateItemAsync(Item item)
        {

            var response = await _httpClient.PutAsJsonAsync($"api/Items/{item.Id}", item);

            return response.IsSuccessStatusCode;
        }
        public async Task<bool> UpdateItemAsync(int id, Item item)
        {
            var response = await _httpClient.PutAsJsonAsync($"/api/Item/{id}", item);
            return response.IsSuccessStatusCode;
        }

        public async Task<Category> GetCategoryByNameAsync(string name)
        {
            var categories = await GetCategoriesAsync();
            return categories?.Find(c => string.Equals(c.Name.Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public async Task<bool> ItemExistsAsync(string code, int categoryId)
        {
            var response = await _httpClient.GetAsync($"api/Items/exists?code={Uri.EscapeDataString(code)}&categoryId={categoryId}");
            return response.IsSuccessStatusCode && bool.Parse(await response.Content.ReadAsStringAsync());
        }

    }
}
