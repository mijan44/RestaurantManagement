using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ITableRepository
    {
        Task AddTable(Table table);
        Task UpdateTable(Table table);
        Task DeleteTable(int id);
        Task<List<Table>> GetTableAsync();
        Task<Table> GetTableByIdAsync(int id);
    }
}
