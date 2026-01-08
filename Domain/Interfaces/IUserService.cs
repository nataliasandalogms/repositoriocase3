using UserServiceApi.DTOs;

namespace UserServiceApi.Domain.Interfaces
{
    public interface IUserService
    {
        Task<UserResponseDto> GetUserByIdAsync(int id);
        Task<bool> UserExistsAsync(int id);
    }
}