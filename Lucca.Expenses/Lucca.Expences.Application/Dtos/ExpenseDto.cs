using Lucca.Expences.Domain.Entities;
using Lucca.Expences.Domain.Enums;

namespace Lucca.Expences.Application.Dtos
{
    public class ExpenseDto
    {
        public required int Id { get; set; }
        public DateTime ExpenseCreationDate { get; set; }
        public ExpenseTypeEnum ExpenseType { get; set; }
        public decimal ExpenseAmount { get; set; }
        public required string CodeCurrency { get; set; }
        public required User User { get; set; }
    }
}
