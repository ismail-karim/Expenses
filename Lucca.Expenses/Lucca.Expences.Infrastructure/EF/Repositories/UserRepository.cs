using Lucca.Expences.Domain.Entities;
using Lucca.Expences.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Lucca.Expences.Infrastructure.EF.Repositories
{
    public class UserRepository(
        AppDbContext appDbContext,
        ILogger<UserRepository> logger
        ) : RepositoryBase<User>(appDbContext, logger), IUserRepository
    {

    }
}
