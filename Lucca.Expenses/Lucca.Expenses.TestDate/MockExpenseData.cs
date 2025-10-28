using Lucca.Expences.Domain.Entities;
using Lucca.Expences.Domain.Enums;

namespace Lucca.Expenses.TestDate
{
    public class MockExpenseData
    {
        public static Expense GetExpense(
            DateTime? expenseCreationDate = null,
            ExpenseTypeEnum type = ExpenseTypeEnum.Restaurent,
            decimal amount = 10,
            CurrencyCode? currency = null,
            string comment = "Some comment",
            int userId = default,
            User? user = null
            )
        {
            return new()
            {
                ExpenseCreationDate = DateTime.Now,
                ExpenseAmount = amount,
                ExpenseType = type,
                CodeCurrency = "USD",
                Comment = comment,
                CurrencyCode = MockCurrencyCodeData.GetUsaCurrencyCode(),
                UserId = MockUserData.GetUser().Id,
                User = MockUserData.GetUser()
            };
        }
    }
}
