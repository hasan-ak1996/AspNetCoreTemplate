using AspNetCoreTemplate.Application.Contract.Common.DependencyInjection;
using AspNetCoreTemplate.Application.Contract.Uow;
using Microsoft.EntityFrameworkCore.Storage;

namespace AspNetCoreTemplate.EntityFrameworkCore.EntityFrameworkCore.Uow
{
    public class UnitOfWork(
        AspNetCoreTemplateDbContext dbContext)
        : IUnitOfWork
        //,
        //IScopedDependency
    {
        private IDbContextTransaction? _currentTransaction;

        public int SaveChanges()
        {
            return dbContext.SaveChanges();
        }

        public Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task BeginTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            if (_currentTransaction is not null)
            {
                return;
            }

            _currentTransaction =
                await dbContext.Database.BeginTransactionAsync(
                    cancellationToken);
        }

        public async Task CommitTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            if (_currentTransaction is null)
            {
                return;
            }

            try
            {
                await dbContext.SaveChangesAsync(cancellationToken);

                await _currentTransaction.CommitAsync(
                    cancellationToken);
            }
            catch
            {
                await RollbackTransactionAsync(cancellationToken);

                throw;
            }
            finally
            {
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }

        public async Task RollbackTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            if (_currentTransaction is null)
            {
                return;
            }

            try
            {
                await _currentTransaction.RollbackAsync(
                    cancellationToken);
            }
            finally
            {
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }
    }
}
