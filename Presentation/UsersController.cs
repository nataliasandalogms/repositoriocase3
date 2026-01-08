using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using UserServiceApi.Domain.Interfaces;
using UserServiceApi.DTOs;

namespace UserServiceApi.Presentation
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UsersController> _logger;
        
        public UsersController(IUserService userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger = logger;
        }
        
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetUser(int id)
        {
            try
            {
                // Validação
                if (id <= 0)
                {
                    _logger.LogWarning("ID inválido recebido: {UserId}", id);
                    return BadRequest(ApiResponse<object>.ErrorResponse("ID deve ser maior que zero"));
                }
                
                // Verificação de existência
                var exists = await _userService.UserExistsAsync(id);
                if (!exists)
                {
                    return NotFound(ApiResponse<object>.ErrorResponse($"Usuário com ID {id} não encontrado"));
                }
                
                // Busca do usuário
                var user = await _userService.GetUserByIdAsync(id);
                
                if (user == null)
                    return NotFound(ApiResponse<object>.ErrorResponse($"Usuário com ID {id} não encontrado"));
                    
                return Ok(ApiResponse<UserResponseDto>.SuccessResponse(user, "Usuário encontrado com sucesso"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro inesperado ao processar requisição para usuário com ID {UserId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.ErrorResponse("Ocorreu um erro inesperado. Tente novamente mais tarde."));
            }
        }
    }
}