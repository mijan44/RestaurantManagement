using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository
{
    public class TableRepository : ITableRepository
    {
        private readonly RestaurantDBContext _dbContext;
        public TableRepository(RestaurantDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task AddTable(Table table)
        {
            var existingTable = _dbContext.tables.FirstOrDefault(t => t.TableCode == table.TableCode || t.TableName == table.TableName);
            if (existingTable != null)
            {
                if (!existingTable.Active)
                {
                    
                    existingTable.Active = true;
                    _dbContext.Update(existingTable);
                    await _dbContext.SaveChangesAsync();
                    return;
                }
               
            }
            _dbContext.Add(table);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteTable(int id)
        {
            var table = await _dbContext.tables.FindAsync(id);
            _dbContext.tables.Remove(table);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Table>> GetTableAsync() => await _dbContext.tables.AsNoTracking().ToListAsync();




        public async Task<Table> GetTableByIdAsync(int id)
        {
            var table = await _dbContext.tables.FindAsync(id);
            return table;
        }

        public async Task UpdateTable(Table table)
        {
            var tableRequest = await _dbContext.tables.FindAsync(table.TableId);
            tableRequest.TableCode = table.TableCode;
            tableRequest.TableName = table.TableName;
            await _dbContext.SaveChangesAsync();

        }
    }
}
