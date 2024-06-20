using Application.Interfaces;
using Domain.Entities;
using System.Net.Http.Json;

namespace Presentation.Services
{
    public class ClientTableService : ITableService
    {
        private readonly HttpClient _httpClient;
        public ClientTableService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task AddTable(Table table)
        {
            var data = await _httpClient.PostAsJsonAsync("api/table",table);
        }

        public async Task DeleteTable(int id)
        {
            await _httpClient.DeleteAsync($"api/table/{id}");
        }

        public async Task<List<Table>> GetTableAsync() => await _httpClient.GetFromJsonAsync<List<Table>>("api/table");
        
           
        

        public async Task<Table> GetTableByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Table>($"api/table/{id}");
        }

        public async Task UpdateTable(Table table)
        {
            await _httpClient.PutAsJsonAsync("api/table", table);
        }
    }
}
