using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;


namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TableController : Controller
    {
        private readonly ITableService _tableService;
        public TableController(ITableService tableService)
        {
            _tableService = tableService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var data = await _tableService.GetTableAsync();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _tableService.GetTableByIdAsync(id);
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Add(Table tableRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
           

            var table = new Table
            {
                TableCode = tableRequest.TableCode,
                TableName = tableRequest.TableName,
                Active = true,
            };


            await _tableService.AddTable(table);
            return Ok(table);

        }

        [HttpPut]
        public async Task<IActionResult> Update(Table table)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingTable = await _tableService.GetTableByIdAsync(table.TableId);
            if (existingTable == null)
            {
                return NotFound();
            }

            existingTable.TableCode = table.TableCode;
            existingTable.TableName = table.TableName;


            await _tableService.UpdateTable(existingTable);
            return Ok(existingTable);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existTable = await _tableService.GetTableByIdAsync(id);
            if (existTable == null)
            {
                return NotFound();
            }

            existTable.Active = false;
            await _tableService.UpdateTable(existTable);
            return Ok(existTable);

        }



    }
}
