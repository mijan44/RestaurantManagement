using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class WaiterService : IWaiterService
    {
        private readonly IWaiterRepository _waiterRepository;
        public WaiterService(IWaiterRepository waiterRepository)
        {
            _waiterRepository = waiterRepository;
        }
        public async Task AddWaiter(Waiter waiter)
        {
            await _waiterRepository.AddWaiter(waiter);
        }

        public async Task DeleteWaiter(int id)
        {
            await _waiterRepository.DeleteWaiter(id);
        }

        public async Task<List<Waiter>> GetWaiterAsync()
        {
            return await _waiterRepository.GetWaiterAsync();
        }

        public async Task<Waiter> GetWaiterByIdAsync(int id)
        {
            return await _waiterRepository.GetWaiterByIdAsync(id);
        }

        public async Task UpdateWaiter(Waiter waiter)
        {
            await _waiterRepository.UpdateWaiter(waiter);
        }
    }
}
