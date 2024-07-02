using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemController : Controller
    {
        private readonly IItemService _itemService;
        public ItemController(IItemService itemService)
        {
            _itemService = itemService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var itemResult = await _itemService.GetItemAsync();
            return Ok(itemResult);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Int64 id)
        {
            var result = await _itemService.GetItemByIdAsync(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add(Item requestItem)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var item = new Item
            {
                ItemCode = requestItem.ItemCode,
                ItemName = requestItem.ItemName,
                ItemPrice = requestItem.ItemPrice,
                Picture = requestItem.Picture,
                CategoryId = requestItem.CategoryId,
                Active = true
            };

            await _itemService.AddItem(item);
            return Ok(item);
        }


        [HttpPut]
        public async Task<IActionResult> Update(Item item)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingItem = await _itemService.GetItemByIdAsync(item.ItemId);
            if (existingItem == null)
            {
                return NotFound();
            }

            existingItem.ItemCode = item.ItemCode;
            existingItem.ItemName = item.ItemName;
            existingItem.ItemPrice = item.ItemPrice;
            existingItem.Picture = item.Picture;

            await _itemService.UpdateItem(existingItem);
            return Ok(existingItem);

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Int64 id)
        {
            var existingItem = await _itemService.GetItemByIdAsync(id);
            if (existingItem == null)
            {
                return NotFound();
            }
            existingItem.Active = false;
            await _itemService.UpdateItem(existingItem);
            return Ok(existingItem);
        }

    }
}
