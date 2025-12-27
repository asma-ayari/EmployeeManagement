using EmployeeManagement.Models;

namespace  EmployeeManagment.Webb.Services
{
    public interface IDepartmentService
    {
        Task<IEnumerable<Department>> GetDepartments();
        Task<Department> GetDepartment(int id);
    }
}