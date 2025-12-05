using EmployeeWebAPI.Models.Repositories;
using MesClasses.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeWebAPI.Controllers
{
    [Route("api/departments")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentRepository departmentRepository;

        public DepartmentController(IDepartmentRepository departmentRepository)
        {
            this.departmentRepository = departmentRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Department>>> GetDepartments()
        {
            try
            {
                var departments = await departmentRepository.GetDepartments();
                return Ok(departments);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving data: {ex.Message}");
            }
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Department>> GetDepartment(int id)
        {
            try
            {
                var department = await departmentRepository.GetDepartment(id);

                if (department == null)
                    return NotFound($"Department with Id = {id} not found");

                return Ok(department);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving data: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<Department>> CreateDepartment(Department department)
        {
            try
            {
                if (department == null)
                    return BadRequest("Department object is null");

                var createdDepartment = await departmentRepository.AddDepartment(department);

                return CreatedAtAction(nameof(GetDepartment),
                    new { id = createdDepartment.DepartmentId },
                    createdDepartment);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error creating department: {ex.Message}");
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Department>> UpdateDepartment(int id, Department department)
        {
            try
            {
                if (id != department.DepartmentId)
                    return BadRequest("Department ID mismatch");

                var existingDepartment = await departmentRepository.GetDepartment(id);
                if (existingDepartment == null)
                    return NotFound($"Department with Id = {id} not found");

                var updatedDepartment = await departmentRepository.UpdateDepartment(department);
                return Ok(updatedDepartment);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error updating department: {ex.Message}");
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Department>> DeleteDepartment(int id)
        {
            try
            {
                var departmentToDelete = await departmentRepository.GetDepartment(id);
                if (departmentToDelete == null)
                    return NotFound($"Department with Id = {id} not found");

                var deletedDepartment = await departmentRepository.DeleteDepartment(id);
                return Ok(deletedDepartment);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error deleting department: {ex.Message}");
            }
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Department>>> SearchDepartments(string name)
        {
            try
            {
                var result = await departmentRepository.SearchDepartments(name);

                if (result == null || !result.Any())
                    return NotFound("No departments match your search");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error searching departments: {ex.Message}");
            }
        }
    }
}
