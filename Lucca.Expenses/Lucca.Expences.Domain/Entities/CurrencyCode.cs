namespace Lucca.Expences.Domain.Entities
{
    public class CurrencyCode
    {
        public string Code { get; set; } = default!;
        public string Description { get; set; } = default!;
        public List<Expense> Expenses { get; set; } = new();
        public List<User> Users { get; set; } = new();
    }
}
