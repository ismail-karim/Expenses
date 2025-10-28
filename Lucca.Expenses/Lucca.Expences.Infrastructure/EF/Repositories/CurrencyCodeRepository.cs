using Lucca.Expences.Domain.Entities;
using Lucca.Expences.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Lucca.Expences.Infrastructure.EF.Repositories
{
    public class CurrencyCodeRepository(
        AppDbContext appDbContext,
        ILogger<CurrencyCodeRepository> logger) : RepositoryBase<CurrencyCode>(appDbContext, logger), ICurrencyCodeRepository
    {
    }
}
