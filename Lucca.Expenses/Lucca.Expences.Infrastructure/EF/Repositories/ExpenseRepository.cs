using Lucca.Expences.Domain.Entities;
using Lucca.Expences.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lucca.Expences.Infrastructure.EF.Repositories
{
    public class ExpenseRepository(
        AppDbContext appDbContext,
        ILogger<ExpenseRepository> logger) : RepositoryBase<Expense>(appDbContext, logger), IExpenseRepository
    {
        
        public async Task<Expense?> GetExpenseByUserIdAsync(int userId, CancellationToken cancellationToken)
        {
            if (userId <= 0)
                throw new ArgumentException("The user Id should be > 0");

            return await ManageQuery(e => e.UserId == userId, null, true).FirstOrDefaultAsync(cancellationToken);
        }
    }
}
