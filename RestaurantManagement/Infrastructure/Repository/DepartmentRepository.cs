using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;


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

        public async Task DeleteDepartment(int id)
        {

            var department = await _dbContext.departments.FindAsync(id);

            _dbContext.departments.Remove(department);
            await _dbContext.SaveChangesAsync();


            //_dbContext.Remove(id);
            //await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Department>> GetAsync() => await _dbContext.departments.AsNoTracking().ToListAsync();

        public async Task<Department> GetByIdAsync(int id)
        {
            var department = await _dbContext.departments.FindAsync(id);
            return department;
        }

        public async Task UpdateDepartment(Department department)
        {
            var dept = await _dbContext.departments.FindAsync(department.DepartmentId);
            dept.DepartmentCode = department.DepartmentCode;
            dept.DepartmentName = department.DepartmentName;
            //_dbContext.Update(department);
            await _dbContext.SaveChangesAsync();
        }



    }
}
