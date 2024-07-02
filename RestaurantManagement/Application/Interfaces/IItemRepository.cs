using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IItemRepository
    {
        Task AddItem(Item item);
        Task UpdateItem(Item item);
        Task DeleteItem(Int64 id);
        Task<List<Item>> GetItemAsync();
        Task<Item> GetItemByIdAsync(Int64 id);
    }
}
