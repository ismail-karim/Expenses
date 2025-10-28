using Lucca.Expences.Domain.Enums;

namespace Lucca.Expences.Domain.Entities
{
    public class Expense : EntityBase
    {
        public DateTime ExpenseCreationDate { get; set; }
        public ExpenseTypeEnum ExpenseType { get; set; }
        public decimal ExpenseAmount { get; set; }
        public required string CodeCurrency { get; set; }
        public CurrencyCode CurrencyCode { get; set; } = default!;
        public required string Comment { get; set; }
        public int UserId { get; set; }
        public required User User { get; set; }
    }
}
