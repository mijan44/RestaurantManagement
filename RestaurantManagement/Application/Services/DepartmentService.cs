using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _repositoryDepartment;
        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _repositoryDepartment = departmentRepository;
        }
        public async Task AddDepartment(Department department)
        {
            await _repositoryDepartment.AddDepartment(department);
        }

        public async Task DeleteDepartment(int id)
        {
            await _repositoryDepartment.DeleteDepartment(id);
        }

        public async Task<List<Department>> GetAsync()
        {
            return await _repositoryDepartment.GetAsync();
            // return new List<Department>();
        }

        public async Task<Department> GetByIdAsync(int id)
        {
           return await _repositoryDepartment.GetByIdAsync(id);
        }

        public async Task UpdateDepartment(Department department)
        {
            await _repositoryDepartment.UpdateDepartment(department);
        }
    }
}
