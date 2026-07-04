namespace MyERP.Modules.Identity.Application.Abstractions
{
    public interface IIdentityUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        /// <summary>شروع یک Transaction صریح (برای عملیات چند مرحله‌ای)</summary>
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);

        /// <summary>Commit و پایان Transaction</summary>
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);

        /// <summary>Rollback و لغو Transaction</summary>
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    }
}
