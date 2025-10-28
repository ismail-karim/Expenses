using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using Lucca.Expences.Application.Dtos;
using Lucca.Expences.Application.Interfaces;
using Lucca.Expences.Domain.Entities;
using Lucca.Expences.Domain.Interfaces;

namespace Lucca.Expences.Application.Services
{
    public class ExpenseService(
        IExpenseRepository repository,
        IUserService userService,
        IValidator<CreateExpenseDto> createExpenseValidator,
        IMapper mapper)
        : ServiceBase<Expense>(repository, mapper), IExpenseService
    {
        public async Task<CreationExpenseResultDto> CreateExpenseAsync(CreateExpenseDto dto, CancellationToken cancellationToken)
        {
            ValidationResult validatorResult = createExpenseValidator.Validate(dto);

            if (!validatorResult.IsValid)
                throw new ValidationException(validatorResult.Errors);

            //Verify if user exist
            User user = await userService.GetById(dto.UserId, cancellationToken);

            if (user == null)
                throw new InvalidOperationException($"The user with the folliwing ID {dto.UserId} don't existe");

            //Verify if the currency codes are same
            if (!string.Equals(user.CodeCurrency, dto.CodeCurrency, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"The expense currency don't match with user's currency");

            var expense = _mapper.Map<Expense>(dto);
            await _repository.SaveChangesAsync(cancellationToken);
            return _mapper.Map<CreationExpenseResultDto>(expense);
        }

        public async Task<ExpenseDto> RetreiveExpenseByUserIdAsync(int userId,  CancellationToken cancellationToken)
        {
            if (userId <= 0)
                throw new ArgumentException("The user ID should > 0");
            Expense? expense = await repository.GetExpenseByUserIdAsync(userId, cancellationToken);
            if (expense == null)
                throw new ArgumentException($"The expense by the given user id {userId} was not found");

            return _mapper.Map<ExpenseDto>(expense);
        }
    }
}
