public class Employee
{
    public int Id { get; set; }

    public string EmployeeName { get; set; }

    public string Email { get; set; }

    public string MobileNumber { get; set; } 

    public string Department { get; set; }

    public string Designation { get; set; }

    public DateTime JoiningDate { get; set; }

    public string? Address { get; set; }

    public string? Gender { get; set; }

    public decimal? Salary { get; set; }

    public bool IsDeleted { get; set; }
}