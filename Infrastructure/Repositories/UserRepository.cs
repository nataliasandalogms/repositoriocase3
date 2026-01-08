using UserServiceApi.Domain.Interfaces;
using UserServiceApi.Domain.Models;

namespace UserServiceApi.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly List<User> _users = new()
        {
            new User { Id = 1, Name = "João Silva", Email = "joao@email.com" },
            new User { Id = 2, Name = "Maria Santos", Email = "maria@email.com" },
            new User { Id = 3, Name = "Carlos Oliveira", Email = "carlos@email.com" }
        };

        public Task<User?> GetByIdAsync(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            return Task.FromResult(user);
        }

        public Task<bool> ExistsAsync(int id)
        {
            var exists = _users.Any(u => u.Id == id);
            return Task.FromResult(exists);
        }
    }
}