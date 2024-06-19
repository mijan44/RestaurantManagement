using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class TableService : ITableService
    {
        private readonly ITableRepository _tableRepository;
        public TableService(ITableRepository tableRepository)
        {
            _tableRepository = tableRepository;
        }
        public async Task AddTable(Table table)
        {
            await _tableRepository.AddTable(table);
        }

        public async Task DeleteTable(int id)
        {
            await _tableRepository.DeleteTable(id);
        }

        public async Task<List<Table>> GetTableAsync()
        {
            return await _tableRepository.GetTableAsync();
        }

        public async Task<Table> GetTableByIdAsync(int id)
        {
            return await _tableRepository.GetTableByIdAsync(id);
        }

        public async Task UpdateTable(Table table)
        {
            await _tableRepository.UpdateTable(table);
        }
    }
}
