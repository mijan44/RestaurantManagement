using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IItemCategoryRepository
    {
        Task AddItemCategory(ItemCategory itemCategory);
        Task UpdateItemCategory(ItemCategory itemCategory);
        Task DeleteItemCategory(int id);
        Task<List<ItemCategory>> GetItemCategoryAsync();
        Task<ItemCategory> GetItemCategoryByIdAsync(int id);
    }
}
