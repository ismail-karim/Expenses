using AutoMapper;
using Lucca.Expences.Application.Interfaces;
using Lucca.Expences.Domain.Entities;
using Lucca.Expences.Domain.Interfaces;

namespace Lucca.Expences.Application.Services
{
    public class UserService(
        IUserRepository repository,
        IMapper mapper) : ServiceBase<User>(repository, mapper), IUserService
    {
    }
}
