
using EmployeeManagement.Models;

namespace EmployeeManagement.Repositories.Interfaces
{
    public interface IAuthRepository
    {
        Task<User?> Login(LoginModel model);
    }
}
