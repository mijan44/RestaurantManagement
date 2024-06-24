using Application.Interfaces;
using Domain.Entities;
using System.Net.Http.Json;

namespace Presentation.Services
{
    public class ClientItemCategoryService : IItemCategoryService
    {
        private readonly HttpClient _httpClient;
        public ClientItemCategoryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task AddItemCategory(ItemCategory itemCategory)
        {
            var data = await _httpClient.PostAsJsonAsync("api/ItemCategory", itemCategory);
        }

        public async Task DeleteItemCategory(int id)
        {
            await _httpClient.DeleteAsync($"api/ItemCategory/{id}");
        }

        public async Task<List<ItemCategory>> GetItemCategoryAsync() => await _httpClient.GetFromJsonAsync<List<ItemCategory>>("api/ItemCategory");
        
           
        

        public async Task<ItemCategory> GetItemCategoryByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<ItemCategory>($"api/ItemCategory/{id}");
        }

        public async Task UpdateItemCategory(ItemCategory itemCategory)
        {
            await _httpClient.PutAsJsonAsync("api/ItemCategory", itemCategory);
        }
    }
}
