using Application.Interfaces;
using Domain.Entities;
using System.Net.Http.Json;

namespace Presentation.Services
{
    public class DeptService : IDepartmentService
    {
        private readonly HttpClient _httpClient;
        public DeptService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task AddDepartment(Department department)
        {
            var data = await _httpClient.PostAsJsonAsync("api/department", department);
        }

        public async Task DeleteDepartment(int id)
        {
            await _httpClient.DeleteAsync($"api/department/{id}");
        }

        public async Task<List<Department>> GetAsync() => await _httpClient.GetFromJsonAsync<List<Department>>("api/department");


        public async Task<Department> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Department>($"api/department/{id}");
        }


        public async Task UpdateDepartment(Department department)
        {
            await _httpClient.PutAsJsonAsync("api/department", department);
        }

    }
}
