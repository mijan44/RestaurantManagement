using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WaiterController : Controller
    {
        private readonly IWaiterService _serviceWaiter;
        public WaiterController(IWaiterService serviceWaiter)
        {
            _serviceWaiter = serviceWaiter;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var data = await _serviceWaiter.GetWaiterAsync();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<Waiter> GetById(int id)
        {
            var data = await _serviceWaiter.GetWaiterByIdAsync(id);
            return (data);
        }

        [HttpPost]
        public async Task<IActionResult>Add(Waiter waiterRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var waiter = new Waiter
            {
                WaiterCode = waiterRequest.WaiterCode,
                WaiterName = waiterRequest.WaiterName
            };
            await _serviceWaiter.AddWaiter(waiter);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult>Update(Waiter waiter)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingWaiter = await _serviceWaiter.GetWaiterByIdAsync(waiter.WaiterId);
            if(existingWaiter == null)
            {
                return NotFound();
            }

            existingWaiter.WaiterCode = waiter.WaiterCode;
            existingWaiter.WaiterName = waiter.WaiterName;


            await _serviceWaiter.UpdateWaiter(existingWaiter);
            return Ok(existingWaiter);
     
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult>Delete(int id)
        {
            await _serviceWaiter.DeleteWaiter(id);
            return Ok();
        }



    }
}
