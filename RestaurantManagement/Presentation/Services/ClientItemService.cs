using Application.Interfaces;
using Domain.Entities;
using System.Net.Http.Json;

namespace Presentation.Services
{
    public class ClientItemService : IItemService
    {
        private readonly HttpClient _httpClient;
        public ClientItemService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task AddItem(Item item)
        {
            var data = await _httpClient.PostAsJsonAsync("api/item", item);
        }

        public async Task DeleteItem(Int64 id)
        {
            await _httpClient.DeleteAsync($"api/item/{id}");
        }

        public async Task<List<Item>> GetItemAsync() => await _httpClient.GetFromJsonAsync<List<Item>>("api/item");
        
            
        

        public async Task<Item> GetItemByIdAsync(Int64 id)
        {
            return await _httpClient.GetFromJsonAsync<Item>($"api/item/{id}");
        }

        public async Task UpdateItem(Item item)
        {
            await _httpClient.PutAsJsonAsync("api/item",item);
        }
    }
}
