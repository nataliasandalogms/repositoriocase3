using UserServiceApi.Domain.Models;

namespace UserServiceApi.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}