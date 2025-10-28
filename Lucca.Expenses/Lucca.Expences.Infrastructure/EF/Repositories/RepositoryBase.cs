using Lucca.Expences.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace Lucca.Expences.Infrastructure.EF.Repositories
{
    public abstract class RepositoryBase<TModel> : IRepositoryBase<TModel>
        where TModel : class
    {
        protected readonly AppDbContext _appDbContext;
        protected readonly ILogger _logger;

        protected RepositoryBase(AppDbContext appDbContext, ILogger logger)
        {
            _appDbContext = appDbContext
                ?? throw new ArgumentException(nameof(appDbContext));
            _logger = logger
                ?? throw new ArgumentException(nameof(_logger));
        }


        public async Task AddAsync(TModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model), "Model cannot be null");
            await _appDbContext.GetDbSet<TModel>().AddAsync(model);
        }

        public async Task<TModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                throw new ArgumentException("ID must be > 0.", nameof(id));
            TModel? model =
                await _appDbContext
                .GetDbSet<TModel>()
                .FindAsync(new object[] { id }, cancellationToken);
            return model;
        }

        public async Task<Task> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await _appDbContext
                .SaveChangesAsync(cancellationToken);
            return Task.CompletedTask;
        }
        public Task DeleteAsync(TModel model, CancellationToken cancellationToken = default)
        {
            _appDbContext
                .GetDbSet<TModel>()
                .Remove(model);
            return Task.CompletedTask;
        }

        protected IQueryable<TModel> ManageQuery(Expression<Func<TModel, bool>>? expression, Func<IQueryable<TModel>,IOrderedQueryable<TModel>>? orderBy,bool tracking )
        {
            IQueryable<TModel> query = _appDbContext.GetDbSet<TModel>().AsQueryable();

            if (expression != null)
                query = query.Where(expression);

            if(orderBy != null)
                query = orderBy(query);

            if(!tracking)
                query.AsNoTracking();

            return query;
        }

    }
}
