using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ItemCategoryService : IItemCategoryService
    {
        private readonly IItemCategoryRepository _itemCategoryRepository;
        public ItemCategoryService(IItemCategoryRepository itemCategoryRepository)
        {
            _itemCategoryRepository = itemCategoryRepository;
        }

        public async Task AddItemCategory(ItemCategory itemCategory)
        {
            await _itemCategoryRepository.AddItemCategory(itemCategory);
        }

        public async Task DeleteItemCategory(int id)
        {
            await _itemCategoryRepository.DeleteItemCategory(id);
        }

        public async Task<List<ItemCategory>> GetItemCategoryAsync()
        {
            return await _itemCategoryRepository.GetItemCategoryAsync();
        }

        public async Task<ItemCategory> GetItemCategoryByIdAsync(int id)
        {
            return await _itemCategoryRepository.GetItemCategoryByIdAsync(id);
        }

        public async Task UpdateItemCategory(ItemCategory itemCategory)
        {
            await _itemCategoryRepository.UpdateItemCategory(itemCategory);
        }
    }
}
