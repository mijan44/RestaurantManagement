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
    }
}
