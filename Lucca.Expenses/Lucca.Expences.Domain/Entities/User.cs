namespace Lucca.Expences.Domain.Entities
{
    public class User : EntityBase
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string CodeCurrency { get; set; }
        public required CurrencyCode CurrencyCode { get; set; }
        public IEnumerable<Expense> Expenses { get; set; } = new List<Expense>();

    }
}
