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
    public class ItemCategoryRepository : IItemCategoryRepository
    {
        private readonly RestaurantDBContext _dbContext;
        public ItemCategoryRepository(RestaurantDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task AddItemCategory(ItemCategory itemCategory)
        {
            var existingItemCategory = _dbContext.itemCategories.FirstOrDefault(c => c.CategoryCode == itemCategory.CategoryCode || c.CategoryName == itemCategory.CategoryName);
            if (existingItemCategory != null)
            {
                existingItemCategory.CategoryCode = itemCategory.CategoryCode;
                existingItemCategory.CategoryName = itemCategory.CategoryName;
                existingItemCategory.Active = true;
               
                _dbContext.Update(existingItemCategory);
                await _dbContext.SaveChangesAsync();
                return;
            }
            //var itemcategories = new ItemCategory();
            //itemcategories.CategoryCode = itemCategory.CategoryCode;
            //itemcategories.CategoryName = itemCategory.CategoryName;
            _dbContext.Add(itemCategory);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteItemCategory(int id)
        {
            var itemCategory = await _dbContext.itemCategories.FindAsync(id);
            _dbContext.itemCategories.Remove(itemCategory);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<ItemCategory>> GetItemCategoryAsync() => await _dbContext.itemCategories.AsNoTracking().ToListAsync();
        
           
        

        public async Task<ItemCategory> GetItemCategoryByIdAsync(int id)
        {
            var categoryItem = await _dbContext.itemCategories.FindAsync(id);
            return categoryItem;
        }

        public async Task UpdateItemCategory(ItemCategory itemCategory)
        {
            
            var categoryRequest = await _dbContext.itemCategories.FindAsync(itemCategory.CategoryId);
            categoryRequest.CategoryCode = itemCategory.CategoryCode;   
            categoryRequest.CategoryName = itemCategory.CategoryName;
           
            await _dbContext.SaveChangesAsync();
        }
    }
}
