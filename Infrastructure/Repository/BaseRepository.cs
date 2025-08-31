namespace Infrastructure.Repository
{
    public class BaseRepository
    {
        public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
        {
            protected readonly ApplicationDbContext _context;
            protected readonly DbSet<T> _dbSet;

            public BaseRepository(ApplicationDbContext context)
            {
                _context = context;
                _dbSet = _context.Set<T>();
            }

            #region Operaciones de lectura

            public async Task<T> GetByIdAsync(int id)
            {
                return await _dbSet.FindAsync(id);
            }

            public async Task<T> GetByIdAsync(int id)
            {
                return await _dbSet.FindAsync(id);
            }

            public async Task<T> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
            {
                return await _dbSet.FirstOrDefaultAsync(predicate);
            }

            public async Task<IEnumerable<T>> GetAllAsync()
            {
                return await _dbSet.ToListAsync();
            }

            public async Task<IEnumerable<T>> GetWhereAsync(Expression<Func<T, bool>> predicate)
            {
                return await _dbSet.Where(predicate).ToListAsync();
            }

            #endregion

            #region Operaciones con includes

            public async Task<T> GetByIdWithIncludesAsync(int id, params Expression<Func<T, object>>[] includes)
            {
                IQueryable<T> query = _dbSet;

                foreach (var include in includes)
                {
                    query = query.Include(include);
                }

                return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
            }

            public async Task<T> GetByIdWithIncludesAsync(int id, params Expression<Func<T, object>>[] includes)
            {
                IQueryable<T> query = _dbSet;

                foreach (var include in includes)
                {
                    query = query.Include(include);
                }

                return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
            }

            public async Task<IEnumerable<T>> GetWhereWithIncludesAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
            {
                IQueryable<T> query = _dbSet;

                foreach (var include in includes)
                {
                    query = query.Include(include);
                }

                return await query.Where(predicate).ToListAsync();
            }

            #endregion

            #region Operaciones de paginación

            public async Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize)
            {
                var totalCount = await _dbSet.CountAsync();
                var items = await _dbSet
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return (items, totalCount);
            }

            public async Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(Expression<Func<T, bool>> predicate, int pageNumber, int pageSize)
            {
                var query = _dbSet.Where(predicate);
                var totalCount = await query.CountAsync();
                var items = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return (items, totalCount);
            }

            #endregion

            #region Operaciones de escritura

            public async Task AddAsync(T entity)
            {
                await _dbSet.AddAsync(entity);
            }

            public async Task AddRangeAsync(IEnumerable<T> entities)
            {
                await _dbSet.AddRangeAsync(entities);
            }

            public void Update(T entity)
            {
                _dbSet.Update(entity);
            }

            public void UpdateRange(IEnumerable<T> entities)
            {
                _dbSet.UpdateRange(entities);
            }

            public void Remove(T entity)
            {
                _dbSet.Remove(entity);
            }

            public void RemoveRange(IEnumerable<T> entities)
            {
                _dbSet.RemoveRange(entities);
            }

            #endregion

            #region Operaciones de verificación

            public async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
            {
                return await _dbSet.AnyAsync(predicate);
            }

            public async Task<int> CountAsync()
            {
                return await _dbSet.CountAsync();
            }

            public async Task<int> CountAsync(Expression<Func<T, bool>> predicate)
            {
                return await _dbSet.CountAsync(predicate);
            }

            #endregion
        }
    }
}