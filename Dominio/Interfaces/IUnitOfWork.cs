using System.Data.Common;

namespace Dominio.Interfaces
{
    public interface IUnitOfWork: IAsyncDisposable,IDisposable
    {
        DbConnection Connection { get; }
        DbTransaction Transaction { get; }

        Task BeginTransactionAsync(CancellationToken cancellationToken=default);
        Task CommitAsync(CancellationToken cancellationToken=default);
        Task RollbackAsync(CancellationToken cancellationToken = default);
    }
}
