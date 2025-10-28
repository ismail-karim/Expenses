using Lucca.Expences.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Lucca.Expences.Infrastructure.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            //Primary key
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id)
                .ValueGeneratedOnAdd(); //For auto increment

            //Constraintes
            builder.Property(u => u.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.LastName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.CodeCurrency)
                .IsRequired()
                .HasMaxLength(3)
                .HasColumnName("CurrencyCode");

            //Relation with CurrencyCode
            builder.HasOne(u => u.CurrencyCode)
                .WithMany(c => c.Users)
                .HasForeignKey(u => u.CodeCurrency)
                .HasPrincipalKey(c => c.Code)
                .OnDelete(DeleteBehavior.Restrict);

            //Relation with Expenses
            builder.HasMany(u => u.Expenses)
                .WithOne(e => e.User)
                .HasForeignKey(e => e.UserId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData
                (
                    new User { Id = 1, FirstName = "Anthony", LastName = "Stark", CodeCurrency = "USD", CurrencyCode = default! },
                    new User { Id = 2, FirstName = "Anthony", LastName = "Stark", CodeCurrency = "RUB", CurrencyCode = default! }

                );
        }
    }
}
