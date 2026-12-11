
using EmployeeManagement.Models;

namespace EmployeeManagement.Repositories.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<EmployeeListResult> GetEmployees(string? searchTerm,int pageNumber,int pageSize);
        Task<Employee?> GetEmployeeById(int id);
        Task<bool> AddEmployee(Employee employee);
        Task<bool> UpdateEmployee(Employee employee);
        Task<bool> DeleteEmployee(int id);
        Task<bool> EmployeeEmailExists(string email);
    }
}
