using MesClasses.Models;

namespace EmployeeWebAPI.Models.Repositories
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<Department>> GetDepartments();
        Task<Department> GetDepartment(int departmentId);
        Task<Department> AddDepartment(Department department);
        Task<Department> UpdateDepartment(Department department);
        Task<Department> DeleteDepartment(int departmentId);
        Task<IEnumerable<Department>> SearchDepartments(string name);
    }
}
