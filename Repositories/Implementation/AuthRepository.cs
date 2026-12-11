
using EmployeeManagement.Data;
using EmployeeManagement.Models;
using EmployeeManagement.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EmployeeManagement.Repositories.Implementation
{
    public class AuthRepository : IAuthRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public AuthRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<User?> Login(LoginModel model)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT Id, Username, Email, PasswordHash,
                       IsActive, CreatedDate
                FROM Users
                WHERE Email = @Email AND IsActive = 1";

            using var command = new SqlCommand(query, connection);

            command.Parameters.Add("@Email", SqlDbType.VarChar, 150)
                .Value = model.Email;

            using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                return null;
            }

            var user = new User
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Username = reader.GetString(reader.GetOrdinal("Username")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
            };

            // Verify entered password against stored BCrypt hash
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(
                model.Password,
                user.PasswordHash
            );

            if (!isPasswordValid)
            {
                return null;
            }

            return user;
        }
    }
}
