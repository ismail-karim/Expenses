using Lucca.Expences.Domain.Entities;
using Lucca.Expences.Infrastructure.EF;
using Lucca.Expences.Infrastructure.EF.Repositories;
using Lucca.Expenses.TestDate;
using Microsoft.Extensions.Logging.Abstractions;

namespace Lucca.Expenses.Infrastructure.Tests.Repositories
{
    public class UserRepositoryTest : IDisposable
    {
        private readonly AppDbContext _appDbContext;
        private readonly UserRepository _userRepository;


        public UserRepositoryTest()
        {
            var options = InMemoryContext.CreateNewContexOIptions();
            _appDbContext = new AppDbContext(options);
            _userRepository = new UserRepository(_appDbContext, NullLogger<UserRepository>.Instance);
        }
        public void Dispose() => _appDbContext.Dispose();

        [Fact]
        public async Task GetByIdAsync_ShouldReturnAUser()
        {
            User user = MockUserData.GetUser();
            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();
            User? result = await _userRepository.GetByIdAsync(2, new CancellationToken());
        }
    }
}
