using Lucca.Expences.Domain.Entities;

namespace Lucca.Expences.Domain.Interfaces
{
    public interface IExpenseRepository : IRepositoryBase<Expense>
    {
        Task<Expense?> GetExpenseByUserIdAsync(int userId, CancellationToken cancellationToken);
    }
}
