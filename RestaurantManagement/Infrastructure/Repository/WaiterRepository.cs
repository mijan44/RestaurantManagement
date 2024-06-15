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
    public class WaiterRepository : IWaiterRepository
    {
        private readonly RestaurantDBContext _dbContext;
        public WaiterRepository(RestaurantDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task AddWaiter(Waiter waiter)
        {
            _dbContext.Add(waiter);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteWaiter(int id)
        {
            var waiter = await _dbContext.waiters.FindAsync(id);
            _dbContext.waiters.Remove(waiter);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Waiter>> GetWaiterAsync() => await _dbContext.waiters.AsNoTracking().ToListAsync();


        public async Task<Waiter> GetWaiterByIdAsync(int id)
        {
            var waiter = await _dbContext.waiters.FindAsync(id);
            return waiter;
        }

        public async Task UpdateWaiter(Waiter waiter)
        {
            var waiterRequest = await _dbContext.waiters.FindAsync(waiter.WaiterId);
            waiterRequest.WaiterCode = waiter.WaiterCode;
            waiterRequest.WaiterName = waiter.WaiterName;
            await _dbContext.SaveChangesAsync();

        }
    }
}
