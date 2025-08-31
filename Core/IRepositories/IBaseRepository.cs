namespace Core.IRepositories
{
    public interface IBaseRepository
    {
        public interface IBaseRepository<T> where T : BaseEntity
        {
            // Operaciones de lectura
            Task<T> GetByIdAsync(int id);
            Task<T> GetByIdAsync(int id);
            Task<T> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
            Task<IEnumerable<T>> GetAllAsync();
            Task<IEnumerable<T>> GetWhereAsync(Expression<Func<T, bool>> predicate);

            // Operaciones con includes
            Task<T> GetByIdWithIncludesAsync(int id, params Expression<Func<T, object>>[] includes);
            Task<T> GetByIdWithIncludesAsync(Guid id, params Expression<Func<T, object>>[] includes);
            Task<IEnumerable<T>> GetWhereWithIncludesAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);

            // Operaciones de paginación
            Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize);
            Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(Expression<Func<T, bool>> predicate, int pageNumber, int pageSize);

            // Operaciones de escritura
            Task AddAsync(T entity);
            Task AddRangeAsync(IEnumerable<T> entities);
            void Update(T entity);
            void UpdateRange(IEnumerable<T> entities);
            void Remove(T entity);
            void RemoveRange(IEnumerable<T> entities);

            // Operaciones de verificación
            Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
            Task<int> CountAsync();
            Task<int> CountAsync(Expression<Func<T, bool>> predicate);
        }
    }
}