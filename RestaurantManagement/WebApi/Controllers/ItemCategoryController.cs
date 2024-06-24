using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemCategoryController : Controller
    {
        private readonly IItemCategoryService _categoryService;
        public ItemCategoryController(IItemCategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _categoryService.GetItemCategoryAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _categoryService.GetItemCategoryByIdAsync(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add(ItemCategory itemCategoryRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var itemCategory = new ItemCategory
            {
                CategoryCode = itemCategoryRequest.CategoryCode,
                CategoryName = itemCategoryRequest.CategoryName,
                DepartmentId = itemCategoryRequest.DepartmentId,
                Active = true
            };

            await _categoryService.AddItemCategory(itemCategory);
            return Ok(itemCategory);
        }

        [HttpPut]
        public async Task<IActionResult> Update(ItemCategory itemCategory)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingItemCategory = await _categoryService.GetItemCategoryByIdAsync(itemCategory.CategoryId);
            if (existingItemCategory == null)
            {
                return NotFound();
            }

            existingItemCategory.CategoryCode = itemCategory.CategoryCode;
            existingItemCategory.CategoryName = itemCategory.CategoryName;

            await _categoryService.UpdateItemCategory(existingItemCategory);
            return Ok(existingItemCategory);

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingCategory = await _categoryService.GetItemCategoryByIdAsync(id);
            if(existingCategory == null)
            {
                return NotFound();
            }
            existingCategory.Active = false;
            await _categoryService.UpdateItemCategory(existingCategory);
            return Ok(existingCategory);
            
        }

    }
}
