using MesClasses.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeWebAPI.Models.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly AppDbContext appDbContext;

        public DepartmentRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        public async Task<IEnumerable<Department>> GetDepartments()
        {
            return await appDbContext.Departments.ToListAsync();
        }

        public async Task<Department> GetDepartment(int departmentId)
        {
            return await appDbContext.Departments
                .FirstOrDefaultAsync(d => d.DepartmentId == departmentId);
        }

        public async Task<Department> AddDepartment(Department department)
        {
            var result = await appDbContext.Departments.AddAsync(department);
            await appDbContext.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<Department> UpdateDepartment(Department department)
        {
            var existingDepartment = await appDbContext.Departments
                .FirstOrDefaultAsync(d => d.DepartmentId == department.DepartmentId);

            if (existingDepartment != null)
            {
                existingDepartment.DepartmentName = department.DepartmentName;

                await appDbContext.SaveChangesAsync();
                return existingDepartment;
            }

            return null!;
        }

        public async Task<Department> DeleteDepartment(int departmentId)
        {
            var department = await appDbContext.Departments
                .FirstOrDefaultAsync(d => d.DepartmentId == departmentId);

            if (department != null)
            {
                appDbContext.Departments.Remove(department);
                await appDbContext.SaveChangesAsync();
                return department;
            }

            return null!;
        }

        public async Task<IEnumerable<Department>> SearchDepartments(string name)
        {
            IQueryable<Department> query = appDbContext.Departments;

            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(d => d.DepartmentName.Contains(name));
            }

            return await query.ToListAsync();
        }
    }
}
