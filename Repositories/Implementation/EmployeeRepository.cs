
using EmployeeManagement.Data;
using EmployeeManagement.Models;
using EmployeeManagement.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EmployeeManagement.Repositories.Implementation
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public EmployeeRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<EmployeeListResult> GetEmployees(string? searchTerm,int pageNumber,int pageSize)
        {
            var result = new EmployeeListResult
            {
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            string? searchPattern = null;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string escapedSearch = searchTerm.Trim()
                    .Replace("~", "~~")
                    .Replace("%", "~%")
                    .Replace("_", "~_")
                    .Replace("[", "~[");

                searchPattern = $"%{escapedSearch}%";
            }

            string whereClause = @"WHERE IsDeleted = 0
        AND (
            @SearchPattern IS NULL
            OR EmployeeName LIKE @SearchPattern ESCAPE '~'
            OR Email LIKE @SearchPattern ESCAPE '~'
        )";

            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string countQuery = $@"
        SELECT COUNT(*)
        FROM Employees
        {whereClause}";

            using var countCommand = new SqlCommand(countQuery, connection);

            countCommand.Parameters.Add("@SearchPattern", SqlDbType.VarChar, 302)
                .Value = (object?)searchPattern ?? DBNull.Value;

            result.TotalRecords = Convert.ToInt32(
                await countCommand.ExecuteScalarAsync());

            result.TotalPages = (int)Math.Ceiling(
                result.TotalRecords / (double)pageSize);

            result.PageNumber = result.TotalPages == 0
                ? 1
                : Math.Min(pageNumber, result.TotalPages);

            long offset = ((long)result.PageNumber - 1) * pageSize;

            string dataQuery = $@"
        SELECT Id, EmployeeName, Email, MobileNumber,
               Department, Designation, JoiningDate,
               Address, Gender, Salary, IsDeleted
        FROM Employees
        {whereClause}
        ORDER BY Id DESC
        OFFSET @Offset ROWS
        FETCH NEXT @PageSize ROWS ONLY";

            using var command = new SqlCommand(dataQuery, connection);

            command.Parameters.Add("@SearchPattern", SqlDbType.VarChar, 302)
                .Value = (object?)searchPattern ?? DBNull.Value;

            command.Parameters.Add("@Offset", SqlDbType.BigInt).Value = offset;

            command.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Employees.Add(MapEmployee(reader));
            }

            return result;
        }
        // 1. Get all active employees
        // public async Task<List<Employee>> GetAllEmployees()
        // {
        //     var employees = new List<Employee>();

        //     using var connection = _connectionFactory.CreateConnection();
        //     await connection.OpenAsync();

        //     string query = @"
        //         SELECT Id, EmployeeName, Email, MobileNumber,
        //                Department, Designation, JoiningDate,
        //                Address, Gender, Salary, IsDeleted
        //         FROM Employees
        //         WHERE IsDeleted = 0
        //         ORDER BY Id DESC";

        //     using var command = new SqlCommand(query, connection);
        //     using var reader = await command.ExecuteReaderAsync();

        //     while (await reader.ReadAsync())
        //     {
        //         employees.Add(MapEmployee(reader));
        //     }

        //     return employees;
        // }

        // 2. Get employee by ID
        public async Task<Employee?> GetEmployeeById(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT Id, EmployeeName, Email, MobileNumber,
                       Department, Designation, JoiningDate,
                       Address, Gender, Salary, IsDeleted
                FROM Employees
                WHERE Id = @Id AND IsDeleted = 0";

            using var command = new SqlCommand(query, connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return MapEmployee(reader);
            }

            return null;
        }

        // 3. Add employee
        public async Task<bool> AddEmployee(Employee employee)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                INSERT INTO Employees
                (EmployeeName, Email, MobileNumber, Department,
                 Designation, JoiningDate, Address, Gender, Salary)
                VALUES
                (@EmployeeName, @Email, @MobileNumber, @Department,
                 @Designation, @JoiningDate, @Address, @Gender, @Salary)";

            using var command = new SqlCommand(query, connection);

            AddEmployeeParameters(command, employee);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        // 4. Update employee
        public async Task<bool> UpdateEmployee(Employee employee)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                UPDATE Employees
                SET EmployeeName = @EmployeeName,
                    Email = @Email,
                    MobileNumber = @MobileNumber,
                    Department = @Department,
                    Designation = @Designation,
                    JoiningDate = @JoiningDate,
                    Address = @Address,
                    Gender = @Gender,
                    Salary = @Salary,
                    ModifiedDate = GETDATE()
                WHERE Id = @Id AND IsDeleted = 0";

            using var command = new SqlCommand(query, connection);

            AddEmployeeParameters(command, employee);

            command.Parameters.Add("@Id", SqlDbType.Int).Value = employee.Id;

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        // 5. Soft delete employee
        public async Task<bool> DeleteEmployee(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                UPDATE Employees
                SET IsDeleted = 1,
                    ModifiedDate = GETDATE()
                WHERE Id = @Id AND IsDeleted = 0";

            using var command = new SqlCommand(query, connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        private void AddEmployeeParameters(
            SqlCommand command, Employee employee)
        {
            command.Parameters.Add("@EmployeeName", SqlDbType.VarChar, 150)
                .Value = employee.EmployeeName;

            command.Parameters.Add("@Email", SqlDbType.VarChar, 150)
                .Value = employee.Email;

            command.Parameters.Add("@MobileNumber", SqlDbType.VarChar, 15)
                .Value = employee.MobileNumber;

            command.Parameters.Add("@Department", SqlDbType.VarChar, 100)
                .Value = employee.Department;

            command.Parameters.Add("@Designation", SqlDbType.VarChar, 100)
                .Value = employee.Designation;

            command.Parameters.Add("@JoiningDate", SqlDbType.Date)
                .Value = employee.JoiningDate;

            command.Parameters.Add("@Address", SqlDbType.VarChar, 300)
                .Value = (object?)employee.Address ?? DBNull.Value;

            command.Parameters.Add("@Gender", SqlDbType.VarChar, 20)
                .Value = (object?)employee.Gender ?? DBNull.Value;

            command.Parameters.Add("@Salary", SqlDbType.Decimal)
                .Value = (object?)employee.Salary ?? DBNull.Value;
        }

        private Employee MapEmployee(SqlDataReader reader)
        {
            return new Employee
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                EmployeeName = reader.GetString(reader.GetOrdinal("EmployeeName")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                MobileNumber = reader.GetString(reader.GetOrdinal("MobileNumber")),
                Department = reader.GetString(reader.GetOrdinal("Department")),
                Designation = reader.GetString(reader.GetOrdinal("Designation")),
                JoiningDate = reader.GetDateTime(reader.GetOrdinal("JoiningDate")),
                Address = reader.IsDBNull(reader.GetOrdinal("Address"))
                    ? null : reader.GetString(reader.GetOrdinal("Address")),
                Gender = reader.IsDBNull(reader.GetOrdinal("Gender"))
                    ? null : reader.GetString(reader.GetOrdinal("Gender")),
                Salary = reader.IsDBNull(reader.GetOrdinal("Salary"))
                    ? null : reader.GetDecimal(reader.GetOrdinal("Salary")),
                IsDeleted = reader.GetBoolean(reader.GetOrdinal("IsDeleted"))
            };
        }


        public async Task<bool> EmployeeEmailExists(string email)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
        SELECT COUNT(1)
        FROM Employees
        WHERE IsDeleted = 0
        AND LOWER(LTRIM(RTRIM(Email))) = LOWER(@Email)";

            using var command = new SqlCommand(query, connection);

            command.Parameters.Add("@Email", SqlDbType.VarChar, 150)
                .Value = email.Trim();

            int count = Convert.ToInt32(
                await command.ExecuteScalarAsync());

            return count > 0;
        }


    }
}
