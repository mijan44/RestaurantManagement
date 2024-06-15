using Application.Interfaces;
using Domain.Entities;
using System.Net.Http.Json;

namespace Presentation.Services
{
    public class ClientWaiterService : IWaiterService
    {
        private readonly HttpClient _httpClient;
        public ClientWaiterService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task AddWaiter(Waiter waiter)
        {
            var data = await _httpClient.PostAsJsonAsync("api/waiter",waiter);
        }

        public async Task DeleteWaiter(int id)
        {
            await _httpClient.DeleteAsync($"api/waiter/{id}");
        }

        public async Task<List<Waiter>> GetWaiterAsync() => await _httpClient.GetFromJsonAsync<List<Waiter>>("api/waiter");
        
            
        

        public async Task<Waiter> GetWaiterByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Waiter>($"api/waiter/{id}");
        }

        public async Task UpdateWaiter(Waiter waiter)
        {
            await _httpClient.PutAsJsonAsync("api/waiter",waiter);
        }
    }
}
