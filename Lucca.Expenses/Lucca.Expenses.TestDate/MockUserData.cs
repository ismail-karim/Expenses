using Lucca.Expences.Domain.Entities;

namespace Lucca.Expenses.TestDate
{
    public class MockUserData
    {
        public static User GetUser(
            int id = 2,
            string firstName = "Ismail",
            string lasteName = "KARIMALLAH",
            CurrencyCode? currency = null,
            List<Expense>? expenses = null
            )
        {
            return new()
            {
                Id = id,
                FirstName = firstName,
                LastName = lasteName,
                CodeCurrency = "USD",
                CurrencyCode = MockCurrencyCodeData.GetUsaCurrencyCode(),
                Expenses = new List<Expense>() { MockExpenseData.GetExpense() }
            };
        }
    }
}
