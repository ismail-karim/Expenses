namespace Lucca.Expences.Application.Interfaces
{
    /// <summary>
    /// Represents a generic service interface for managing entities and encapsulations busness logic
    /// </summary>
    /// <typeparam name="T">The type of the entity being manager by the service</typeparam>
    public interface IServiceBase<T>
        where T : class
    {
        /// <summary>
        /// Asynchronously adds a new entity.
        /// </summary>
        /// <param name="entity">The entity to add. Cannot be null.</param>
        /// <param name="cancellationToken">pass-through cancellation token</param>
        /// <returns>A task representing the asynchronous operation</returns>
        Task AddAsync(T entity, CancellationToken cancellationToken);

        /// <summary>
        /// Asynchronously retrieves an entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the entity to retrieve. Must be greater than zero.</param>
        /// <param name="cancellationToken">pass-through cancellation token</param>
        /// <returns>A task representing the asynchronous operation. The result contains the found entity, or null if not found.</returns>
        Task<T> GetById(int id, CancellationToken cancellationToken);

        /// <summary>
        /// Asynchronously updates an existing entity.
        /// </summary>
        /// <param name="entity">The entity to update. Cannot be null.</param>
        /// <param name="cancellationToken">pass-through cancellation token</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task UpdateAsync(T entity, CancellationToken cancellationToken);

        /// <summary>
        /// Asynchronously deletes an entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the entity to delete. Must be greater than zero.</param>
        /// <param name="cancellationToken">pass-through cancellation token</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task DeleteAsync(int id, CancellationToken cancellationToken);
    }
}
