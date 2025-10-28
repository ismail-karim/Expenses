using Lucca.Expences.Application.Dtos;
using Lucca.Expences.Domain.Entities;

namespace Lucca.Expences.Application.Interfaces
{
    public interface IExpenseService : IServiceBase<Expense>
    {
        Task<CreationExpenseResultDto> CreateExpenseAsync(CreateExpenseDto dto, CancellationToken cancellationToken);
        Task<ExpenseDto> RetreiveExpenseByUserIdAsync(int userId, CancellationToken cancellationToken);
    }
}
