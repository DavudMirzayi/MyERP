using Microsoft.EntityFrameworkCore.Storage;
using MyERP.Modules.Identity.Application.Abstractions;
using MyERP.Modules.Identity.Infrastructure.Persistence.DbContexts;

namespace MyERP.Modules.Identity.Infrastructure.UnitOfWork
{
     internal sealed class IdentityUnitOfWork : IIdentityUnitOfWork
        {
            private readonly IdentityDbContext _context;
            private IDbContextTransaction? _currentTransaction;

            public IdentityUnitOfWork(IdentityDbContext context)
            {
                _context = context;
            }

            public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            {
                if (_currentTransaction is not null)
                    throw new InvalidOperationException("در زمان وجود Transaction فعال، از CommitTransactionAsync استفاده کنید؛ چون خودش SaveChangesAsync را انجام می‌دهد.");

                return _context.SaveChangesAsync(cancellationToken);
            }

            public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
            {
                if (_currentTransaction is not null)
                    throw new InvalidOperationException("یک Transaction در حال اجرا است.");

                _currentTransaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            }

            public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
            {
                if (_currentTransaction is null)
                    throw new InvalidOperationException("هیچ Transaction فعالی وجود ندارد.");

                try
                {
                    await _context.SaveChangesAsync(cancellationToken);
                    await _currentTransaction.CommitAsync(cancellationToken);
                }
                finally
                {
                    await _currentTransaction.DisposeAsync();
                    _currentTransaction = null;
                }
            }

            public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
            {
                if (_currentTransaction is null)
                    return;

                try
                {
                    await _currentTransaction.RollbackAsync(cancellationToken);
                }
                finally
                {
                    await _currentTransaction.DisposeAsync();
                    _currentTransaction = null;
                }
            }
        }

}


#region How to use

//بدون transaction صریح

//await _userRepository.AddAsync(user, cancellationToken);

//await _unitOfWork.SaveChangesAsync(cancellationToken);

//-------------

//با transaction صریح

//await _unitOfWork.BeginTransactionAsync(cancellationToken);

//try
//{
//    await _userRepository.AddAsync(user, cancellationToken);
//    await _auditLogRepository.AddAsync(log, cancellationToken);

//    await _unitOfWork.CommitTransactionAsync(cancellationToken);
//}
//catch
//{
//    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
//    throw;
//}

#endregion