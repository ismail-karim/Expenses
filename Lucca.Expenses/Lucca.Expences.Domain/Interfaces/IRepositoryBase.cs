namespace Lucca.Expences.Domain.Interfaces
{
    public interface IRepositoryBase<TModel>
        where TModel : class
    {
        Task AddAsync(TModel model);
        /// <summary>
        /// Get item by Id
        /// </summary>
        /// <param name="id">The Id given</param>
        /// <param name="cancellationToken">pass-through cancellation token</param>
        /// <returns></returns>
        Task<TModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);


        /// <summary>
        /// Asynchronously save all changes
        /// </summary>
        /// <param name="cancellationToken">pass-through cancellation token</param>
        /// <returns></returns>
        Task<Task> SaveChangesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete item
        /// </summary>
        /// <param name="model"></param>
        /// <param name="cancellationToken">pass-through cancellation token</param>
        /// <returns></returns>
        Task DeleteAsync(TModel model, CancellationToken cancellationToken = default);
    }
}
