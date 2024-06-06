using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly RestaurantDBContext _dbContext;

        public DepartmentRepository(RestaurantDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task AddDepartment(Department department)
        {
            _dbContext.Add(department);
           await _dbContext.SaveChangesAsync();
        }
    }
}
