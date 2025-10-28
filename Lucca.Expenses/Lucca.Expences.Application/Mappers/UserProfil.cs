using AutoMapper;
using Lucca.Expences.Application.Dtos;
using Lucca.Expences.Domain.Entities;

namespace Lucca.Expences.Application.Mappers
{
    public class UserProfil : Profile
    {
        public UserProfil()
        {
            CreateMap<User, UserDto>();
        }
    }
}
