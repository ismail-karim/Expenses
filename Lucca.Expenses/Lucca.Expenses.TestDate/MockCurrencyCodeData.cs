using Lucca.Expences.Domain.Entities;

namespace Lucca.Expenses.TestDate
{
    public class MockCurrencyCodeData
    {
        public static CurrencyCode GetUsaCurrencyCode(
            string Code = "US",
            string description = "US Dollar",
            List<Expense>? expenses = null,
            List<User>? users = null
            )
        {
            return new()
            {
                Code = Code,
                Description = description,
                Expenses = expenses ?? new(),
                Users = users ?? new()
            };
        }
    }
}
