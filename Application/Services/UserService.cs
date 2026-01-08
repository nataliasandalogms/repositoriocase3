using AutoMapper;
using Microsoft.Extensions.Logging;
using UserServiceApi.Domain.Interfaces;
using UserServiceApi.Domain.Models;
using UserServiceApi.DTOs;

namespace UserServiceApi.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly ILogger<UserService> _logger;
        private readonly IMapper _mapper;
        
        public UserService(IUserRepository repository, ILogger<UserService> logger, IMapper mapper)
        {
            _repository = repository;
            _logger = logger;
            _mapper = mapper;
        }
        
        public async Task<UserResponseDto> GetUserByIdAsync(int id)
        {
            try
            {
                _logger.LogDebug("Buscando usuário com ID {UserId}", id);
                
                var user = await _repository.GetByIdAsync(id);
                
                if (user == null)
                {
                    _logger.LogWarning("Usuário com ID {UserId} não encontrado", id);
                    return null!;
                }
                
                _logger.LogDebug("Usuário encontrado: {UserName}", user.Name);
                
                // Mapear User para UserResponseDto usando AutoMapper
                return _mapper.Map<UserResponseDto>(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar usuário com ID {UserId}", id);
                throw;
            }
        }

        public async Task<bool> UserExistsAsync(int id)
        {
            try
            {
                _logger.LogDebug("Verificando existência do usuário com ID {UserId}", id);
                return await _repository.ExistsAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao verificar existência do usuário com ID {UserId}", id);
                throw;
            }
        }
    }
}