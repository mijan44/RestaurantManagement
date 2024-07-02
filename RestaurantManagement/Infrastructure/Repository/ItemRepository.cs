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
    public class ItemRepository : IItemRepository
    {
        private readonly RestaurantDBContext _dbContext;
        public ItemRepository(RestaurantDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task AddItem(Item item)
        {
            var existingItem = _dbContext.items.FirstOrDefault(x => x.ItemCode == item.ItemCode || x.ItemName == item.ItemName);
            if (existingItem != null)
            {
                existingItem.ItemCode = item.ItemCode;
                existingItem.ItemName = item.ItemName;
                existingItem.ItemPrice = item.ItemPrice;
                existingItem.Picture = item.Picture;
                existingItem.Active = true;

                _dbContext.Update(existingItem);
                await _dbContext.SaveChangesAsync();
                return;
            }
            _dbContext.Add(item);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteItem(Int64 id)
        {
            var item = await _dbContext.items.FindAsync(id);
            _dbContext.items.Remove(item);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Item>> GetItemAsync() => await _dbContext.items.AsNoTracking().ToListAsync();
        
           
        

        public async Task<Item> GetItemByIdAsync(Int64 id)
        {
            var item = await _dbContext.items.FindAsync(id);
            return item;
        }

        public async Task UpdateItem(Item item)
        {
            var itemRequest = await _dbContext.items.FindAsync(item.ItemId);
            itemRequest.ItemCode = item.ItemCode;
            itemRequest.ItemName = item.ItemName;
            itemRequest.ItemPrice = item.ItemPrice;
            itemRequest.Picture = item.Picture;
            
            await _dbContext.SaveChangesAsync();
        }
    }
}
