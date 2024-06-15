using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IWaiterRepository
    {
        Task AddWaiter(Waiter waiter);
        Task UpdateWaiter(Waiter waiter);
        Task DeleteWaiter(int id);
        Task<List<Waiter>> GetWaiterAsync();
        Task<Waiter> GetWaiterByIdAsync(int id);
    }
}
