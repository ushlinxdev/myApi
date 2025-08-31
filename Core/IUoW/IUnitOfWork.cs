namespace Core.IUoW
{
    public interface IUnitOfWork : IDisposable
    {
        // Repositorios genéricos
        IBaseRepository<T> Repository<T>() where T : BaseEntity;

        // Repositorios específicos (opcional)
        IProductRepository ProductRepository { get; }
        IUserRepository UserRepository { get; }
        // Agregar más repositorios específicos aquí...

        // Operaciones de transacción
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);

        // Operaciones de tracking
        void DetachAllEntities();
    }
}