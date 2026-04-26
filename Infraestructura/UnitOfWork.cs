using Dominio.Interfaces;
using Dominio.Interfaces.Repositorio;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;

namespace Infraestructura
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly IConexion _conexion;
        private SqlConnection _connection;
        private SqlTransaction _transaction;
        private bool _disposed;

        public UnitOfWork(IConexion conexion)
        {
            _conexion = conexion;
        }

        public DbConnection Connection => _connection ??= new SqlConnection(_conexion.GetMainConnectionString());

        public DbTransaction Transaction => _transaction;

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (Connection.State != ConnectionState.Open) await Connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            _transaction = (SqlTransaction)Connection.BeginTransaction();
        }

        public async Task CommitAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction == null) throw new InvalidOperationException("No hay transacción activa.");
            try
            {
                await _transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                await RollbackAsync(cancellationToken).ConfigureAwait(false);
                throw;
            }
            finally
            {
                _transaction?.Dispose();
                _transaction = null;
            }
        }

        public async Task RollbackAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction != null) await _transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
            _transaction?.Dispose();
            _transaction = null;
        }

        public async ValueTask DisposeAsync()
        {
            if (_disposed) return;

            try
            {
                if (_transaction != null)
                {
                    _transaction?.Dispose();
                    _transaction = null;
                }

                if (_connection != null)
                {
                    await _connection.CloseAsync().ConfigureAwait(false);
                    await _connection.DisposeAsync().ConfigureAwait(false);
                    _connection = null;
                }
            }
            finally
            {
                _disposed = true;
                GC.SuppressFinalize(this);
            }
        }

        public void Dispose()
        {
            if (_disposed) return;

            _transaction?.Dispose();
            _connection?.Dispose();

            _transaction = null;
            _connection = null;
            _disposed = true;

            GC.SuppressFinalize(this);
        }
    }
}
