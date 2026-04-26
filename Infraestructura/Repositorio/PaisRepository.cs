using Dominio.Entidades;
using Dominio.Interfaces;
using Dominio.Interfaces.Repositorio;
using System.Data;

namespace Infraestructura.Repositorio
{
    public class PaisRepository : IPaisRepository
    {
        private readonly IUnitOfWork _uow;
        public PaisRepository(IUnitOfWork unitOfWork)
        {
            _uow = unitOfWork;
        }

        //public PaisRepository(IUnitOfWork uow) => _uow = (UnitOfWork)uow;

        public async Task<int> AddAsync(Pais entity, CancellationToken cancellationToken)
        {
            using var cmd = _uow.Connection.CreateCommand();
            cmd.Transaction = _uow.Transaction;

            cmd.CommandText = "INSERT INTO Pais (Nombre) VALUES (@nombre); SELECT SCOPE_IDENTITY();";

            var pNombre = cmd.CreateParameter();
            pNombre.ParameterName = "@nombre";
            pNombre.Value = entity.Nombre;
            pNombre.DbType = DbType.String;
            cmd.Parameters.Add(pNombre);

            var result = await cmd.ExecuteScalarAsync(cancellationToken);

            if (result != null && result != DBNull.Value)
            {
                entity.Id = Convert.ToInt32(result);
            }

            return entity.Id;
        }
    }
}
