using EmployeeManagement.Models;

namespace EmployeeManagement.Models
{
    public class EmployeeListResult
    {
        public List<Employee> Employees { get; set; } = new();
        public int TotalRecords { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}