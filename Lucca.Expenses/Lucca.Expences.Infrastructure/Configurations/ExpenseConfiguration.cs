using Lucca.Expences.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lucca.Expences.Infrastructure.Configurations
{
    public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
    {
        public void Configure(EntityTypeBuilder<Expense> builder)
        {
            //Primary key
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            //Contstraintes
            builder.Property(e => e.ExpenseCreationDate)
                .IsRequired();

            builder.Property(e => e.ExpenseType)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(e => e.CodeCurrency)
                .IsRequired()
                .HasMaxLength(3);

            builder.Property(e => e.ExpenseAmount)
                .HasPrecision(12, 2);

            //Relation with currency code
            builder.HasOne(e => e.CurrencyCode)
                .WithMany(e => e.Expenses)
                .HasForeignKey(e => e.CodeCurrency)
                .HasPrincipalKey(c => c.Code)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
