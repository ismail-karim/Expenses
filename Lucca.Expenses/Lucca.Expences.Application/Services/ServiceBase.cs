using AutoMapper;
using Lucca.Expences.Application.Interfaces;
using Lucca.Expences.Domain.Entities;
using Lucca.Expences.Domain.Interfaces;

namespace Lucca.Expences.Application.Services
{
    public abstract class ServiceBase<T>(
        IRepositoryBase<T> repository,
        IMapper mapper
        ) : IServiceBase<T> where T : class, IEntity
    {
        protected readonly IRepositoryBase<T> _repository = repository ?? throw new ArgumentException("Repository cannot be null.");
        protected readonly IMapper _mapper = mapper ?? throw new ArgumentException("Mapper cannot be null.");
        public Task AddAsync(T entity, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(int id, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public async Task<T> GetById(int id, CancellationToken cancellationToken)
        {
            var exsistingEntity = await _repository.GetByIdAsync(id, cancellationToken);
            return exsistingEntity ?? throw new NullReferenceException("Item not found");
        }

        public Task UpdateAsync(T entity, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
