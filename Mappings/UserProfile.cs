using AutoMapper;
using UserServiceApi.Domain.Models;
using UserServiceApi.DTOs;

namespace UserServiceApi.Mappings
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserResponseDto>();
        }
    }
}