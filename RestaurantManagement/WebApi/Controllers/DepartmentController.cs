using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _departmentService;
        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var data = await _departmentService.GetAsync();
            return Ok(data);
        }


        [HttpGet("{id}")]
        public async Task<Department> GetById(int id)
        {
            var data = await _departmentService.GetByIdAsync(id);
            return (data);
        }



        [HttpPost]
        public async Task<IActionResult> Add(Department departmentRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var department = new Department
            {
                DepartmentCode = departmentRequest.DepartmentCode,
                DepartmentName = departmentRequest.DepartmentName

            };
            await _departmentService.AddDepartment(department);
            return Ok();

            //await _departmentService.AddDepartment(department);
            //return Ok();
        }


        [HttpPut]
        public async Task<IActionResult> Update(Department department)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingDepartment = await _departmentService.GetByIdAsync(department.DepartmentId);
            if (existingDepartment == null)
            {
                return NotFound();
            }

            existingDepartment.DepartmentCode = department.DepartmentCode;
            existingDepartment.DepartmentName = department.DepartmentName;


            await _departmentService.UpdateDepartment(existingDepartment);

            return Ok(existingDepartment);
            //await _departmentService.UpdateDepartment(department);
            //return Ok();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _departmentService.DeleteDepartment(id);
            return Ok();
        }


    }
}