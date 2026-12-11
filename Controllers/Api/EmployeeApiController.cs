
using EmployeeManagement.Models;
using EmployeeManagement.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers.Api
{
    [Route("api/[controller]")]
    public class EmployeeApiController : Controller
    {
        private readonly IEmployeeRepository _employeeRepo;
        private readonly ILogger<EmployeeApiController> _logger;
        private const int PageSize = 10;

        public EmployeeApiController(
            IEmployeeRepository employeeRepo,
            ILogger<EmployeeApiController> logger)
        {
            _employeeRepo = employeeRepo;
            _logger = logger;
        }


        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetInt32("UserId") != null;
        }

        #region GetAllEmployees

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? searchTerm, [FromQuery] int pageNumber = 1)
        {
            if (!IsLoggedIn())
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Please login first."
                });
            }

            if (pageNumber < 1)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid page number."
                });
            }

            searchTerm = searchTerm?.Trim();

            if (searchTerm is { Length: > 150 })
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Search term cannot exceed 150 characters."
                });
            }

            try
            {
                var result = await _employeeRepo.GetEmployees(searchTerm, pageNumber, PageSize);

                return Ok(new
                {
                    success = true,
                    data = result.Employees,
                    pagination = new
                    {
                        currentPage = result.PageNumber,
                        pageSize = result.PageSize,
                        totalRecords = result.TotalRecords,
                        totalPages = result.TotalPages
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting employees");

                return StatusCode(500, new
                {
                    success = false,
                    message = "An unexpected error occurred."
                });
            }
        }

        #endregion

        #region GetEmployeeById

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (!IsLoggedIn())
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Please login first."
                });
            }

            if (id <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid employee ID."
                });
            }

            try
            {
                var employee = await _employeeRepo.GetEmployeeById(id);

                if (employee == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Employee not found."
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = employee
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting employee by ID");

                return StatusCode(500, new
                {
                    success = false,
                    message = "An unexpected error occurred."
                });
            }
        }
        #endregion

        #region AddEmployee
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Employee? employee)
        {
            if (!IsLoggedIn())
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Please login first."
                });
            }

            if (employee == null)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Employee data is required."
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid request data."
                });
            }

            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(employee.EmployeeName))
                errors.Add("Employee name is required.");
            else if (employee.EmployeeName.Trim().Length > 150)
                errors.Add("Employee name cannot exceed 150 characters.");

            if (string.IsNullOrWhiteSpace(employee.Email))
                errors.Add("Email is required.");
            else if (!System.Text.RegularExpressions.Regex.IsMatch(
                employee.Email.Trim(),
                @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
                errors.Add("Please enter a valid email.");
            else if (employee.Email.Trim().Length > 150)
                errors.Add("Email cannot exceed 150 characters.");

            if (string.IsNullOrWhiteSpace(employee.MobileNumber))
                errors.Add("Mobile number is required.");
            else if (!System.Text.RegularExpressions.Regex.IsMatch(
                employee.MobileNumber.Trim(),
                @"^\+?[1-9][0-9]{7,14}$") ||
                employee.MobileNumber.Trim().Length > 15)
                errors.Add("Please enter a valid mobile number.");

            if (string.IsNullOrWhiteSpace(employee.Department))
                errors.Add("Department is required.");
            else if (employee.Department.Trim().Length > 100)
                errors.Add("Department cannot exceed 100 characters.");

            if (string.IsNullOrWhiteSpace(employee.Designation))
                errors.Add("Designation is required.");
            else if (employee.Designation.Trim().Length > 100)
                errors.Add("Designation cannot exceed 100 characters.");

            if (employee.JoiningDate == default)
                errors.Add("Joining date is required.");
            else if (employee.JoiningDate.Date > DateTime.Today)
                errors.Add("Joining date cannot be in the future.");

            if (employee.Salary.HasValue && employee.Salary.Value <= 0)
                errors.Add("Salary must be greater than zero.");

            if (!string.IsNullOrWhiteSpace(employee.Address) &&
                employee.Address.Trim().Length > 300)
                errors.Add("Address cannot exceed 300 characters.");

            if (!string.IsNullOrWhiteSpace(employee.Gender) &&
                !new[] { "Male", "Female", "Other" }.Contains(employee.Gender))
                errors.Add("Please select a valid gender.");

            if (errors.Any())
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Validation failed.",
                    errors = errors
                });
            }

            employee.EmployeeName = employee.EmployeeName.Trim();
            employee.Email = employee.Email.Trim();
            employee.MobileNumber = employee.MobileNumber.Trim();
            employee.Department = employee.Department.Trim();
            employee.Designation = employee.Designation.Trim();
            employee.Address = employee.Address?.Trim();

            try
            {
                employee.Email = employee.Email.Trim();

                bool emailExists = await _employeeRepo.EmployeeEmailExists(
                    employee.Email);

                if (emailExists)
                {
                    return Conflict(new
                    {
                        success = false,
                        message = "An employee with this email already exists."
                    });
                }
                bool result = await _employeeRepo.AddEmployee(employee);

                if (result)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Employee added successfully!"
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = "Failed to add employee."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding employee");

                return StatusCode(500, new
                {
                    success = false,
                    message = "An unexpected error occurred."
                });
            }
        }
        #endregion

        #region UpdateEmployee
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Employee? employee)
        {
            if (!IsLoggedIn())
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Please login first."
                });
            }

            if (id <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid employee ID."
                });
            }

            if (employee == null)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Employee data is required."
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid request data."
                });
            }

            if (id != employee.Id)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Employee ID mismatch."
                });
            }

            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(employee.EmployeeName))
                errors.Add("Employee name is required.");
            else if (employee.EmployeeName.Trim().Length > 150)
                errors.Add("Employee name cannot exceed 150 characters.");

            if (string.IsNullOrWhiteSpace(employee.Email))
                errors.Add("Email is required.");
            else if (!System.Text.RegularExpressions.Regex.IsMatch(
                employee.Email.Trim(),
                @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
                errors.Add("Please enter a valid email.");
            else if (employee.Email.Trim().Length > 150)
                errors.Add("Email cannot exceed 150 characters.");

            if (string.IsNullOrWhiteSpace(employee.MobileNumber))
                errors.Add("Mobile number is required.");
            else if (!System.Text.RegularExpressions.Regex.IsMatch(
                employee.MobileNumber.Trim(),
                @"^\+?[1-9][0-9]{7,14}$") ||
                employee.MobileNumber.Trim().Length > 15)
                errors.Add("Please enter a valid mobile number.");

            if (string.IsNullOrWhiteSpace(employee.Department))
                errors.Add("Department is required.");
            else if (employee.Department.Trim().Length > 100)
                errors.Add("Department cannot exceed 100 characters.");

            if (string.IsNullOrWhiteSpace(employee.Designation))
                errors.Add("Designation is required.");
            else if (employee.Designation.Trim().Length > 100)
                errors.Add("Designation cannot exceed 100 characters.");

            if (employee.JoiningDate == default)
                errors.Add("Joining date is required.");
            else if (employee.JoiningDate.Date > DateTime.Today)
                errors.Add("Joining date cannot be in the future.");

            if (employee.Salary.HasValue && employee.Salary.Value <= 0)
                errors.Add("Salary must be greater than zero.");

            if (!string.IsNullOrWhiteSpace(employee.Address) &&
                employee.Address.Trim().Length > 300)
                errors.Add("Address cannot exceed 300 characters.");

            if (!string.IsNullOrWhiteSpace(employee.Gender) &&
                !new[] { "Male", "Female", "Other" }.Contains(employee.Gender))
                errors.Add("Please select a valid gender.");

            if (errors.Any())
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Validation failed.",
                    errors = errors
                });
            }

            employee.EmployeeName = employee.EmployeeName.Trim();
            employee.Email = employee.Email.Trim();
            employee.MobileNumber = employee.MobileNumber.Trim();
            employee.Department = employee.Department.Trim();
            employee.Designation = employee.Designation.Trim();
            employee.Address = employee.Address?.Trim();

            try
            {
                bool result = await _employeeRepo.UpdateEmployee(employee);

                if (result)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Employee updated successfully!"
                    });
                }

                return NotFound(new
                {
                    success = false,
                    message = "Employee not found or already deleted."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating employee");

                return StatusCode(500, new
                {
                    success = false,
                    message = "An unexpected error occurred."
                });
            }
        }
        #endregion

        #region DeleteEmployee

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsLoggedIn())
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Please login first."
                });
            }

            if (id <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid employee ID."
                });
            }

            try
            {
                bool result = await _employeeRepo.DeleteEmployee(id);

                if (!result)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Employee not found or already deleted."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Employee deleted successfully!"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting employee");

                return StatusCode(500, new
                {
                    success = false,
                    message = "An unexpected error occurred."
                });
            }
        }

        #endregion
    }
}
