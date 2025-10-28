using Lucca.Expences.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lucca.Expences.Infrastructure.Configurations
{
    public class CurrencyCodeConfiguration : IEntityTypeConfiguration<CurrencyCode>
    {
        public void Configure(EntityTypeBuilder<CurrencyCode> builder)
        {
            builder.HasKey(c => c.Code);

            builder.Property(c => c.Code)
                .HasMaxLength(3)
                .IsRequired();
            builder.Property(c => c.Description)
                .HasMaxLength(100)
                .IsRequired();

            builder.HasData(
                new CurrencyCode { Code = "USD", Description = "United States Dollar" },
                new CurrencyCode { Code = "RUB", Description = "Russian Ruble" },
                new CurrencyCode { Code = "EUR", Description = "Euro" }
                );
        }
    }
}
