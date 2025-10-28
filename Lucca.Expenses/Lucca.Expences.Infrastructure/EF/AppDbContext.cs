using Lucca.Expences.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Lucca.Expences.Infrastructure.EF
{
    public class AppDbContext : DbContext
    {
        protected AppDbContext() { }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }


        public DbSet<User> Users
            => Set<User>();
        public DbSet<Expense> Expences
            => Set<Expense>();
        public DbSet<CurrencyCode> CurrencyCodes
            => Set<CurrencyCode>();
        public DbSet<T> GetDbSet<T>()
            where T : class
            => Set<T>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
