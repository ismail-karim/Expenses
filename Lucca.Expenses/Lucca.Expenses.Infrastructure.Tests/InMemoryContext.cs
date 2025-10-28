using Lucca.Expences.Infrastructure.EF;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Lucca.Expenses.Infrastructure.Tests
{
    public class InMemoryContext
    {
        //utility methode to create a context with an isolated InMemory database 
        public static DbContextOptions<AppDbContext> CreateNewContexOIptions()
        {
            //Creation of a new provider to avoid sharing the same database between tests
            var serviceProvider = new ServiceCollection()
                .AddEntityFrameworkInMemoryDatabase()
                .BuildServiceProvider();

            var builder = new DbContextOptionsBuilder<AppDbContext>();
            builder.UseInMemoryDatabase("TestDatabase")
                .UseInternalServiceProvider(serviceProvider);
            return builder.Options;
        }
    }
}
