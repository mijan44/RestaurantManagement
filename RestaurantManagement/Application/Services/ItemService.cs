using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ItemService : IItemService
    {
        private readonly IItemRepository _repositoryItem;
        public ItemService(IItemRepository repositoryItem)
        {
            _repositoryItem = repositoryItem;
        }
        public async Task AddItem(Item item)
        {
            await _repositoryItem.AddItem(item);
        }

        public async Task DeleteItem(Int64 id)
        {
            await _repositoryItem.DeleteItem(id);
        }

        public async Task<List<Item>> GetItemAsync()
        {
            return await _repositoryItem.GetItemAsync();
        }

        public async Task<Item> GetItemByIdAsync(Int64 id)
        {
            return await _repositoryItem.GetItemByIdAsync(id);
        }

        public async Task UpdateItem(Item item)
        {
            await _repositoryItem.UpdateItem(item);
        }
    }
}
