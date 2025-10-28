using Lucca.Expences.Domain.Enums;

namespace Lucca.Expences.Application.Dtos
{
    public class CreateExpenseDto
    {
        public DateTime ExpenseCreationDate { get; set; }
        public ExpenseTypeEnum ExpenseType { get; set; }
        public decimal ExpenseAmount { get; set; }
        public required string CodeCurrency { get; set; }
        public required string Comment { get; set; }
        public int UserId { get; set; }
    }
}
