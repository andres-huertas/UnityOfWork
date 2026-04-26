using Dominio.Entidades;
using Dominio.Interfaces;
using Dominio.Interfaces.Repositorio;
using System.Data;

namespace Infraestructura.Repositorio
{
    public class ProvinciaRepository : IProvinciaRepository
    {
        private readonly IUnitOfWork _uow;
        public ProvinciaRepository(IUnitOfWork uow) => _uow = uow;

        public async Task<int> AddAsync(Provincia entity, CancellationToken cancellationToken)
        {
            using var cmd= _uow.Connection.CreateCommand();
            cmd.Transaction= _uow.Transaction;

            cmd.CommandText="INSERT INTO Provincia (Nombre, PaisId) VALUES (@n, @p); SELECT SCOPE_IDENTITY();";
           
            var pNombre = cmd.CreateParameter();
            pNombre.ParameterName = "@n";
            pNombre.Value = entity.Nombre;
            pNombre.DbType = DbType.String;
            cmd.Parameters.Add(pNombre);

            var pProvincia = cmd.CreateParameter();
            pProvincia.ParameterName = "@p";
            pProvincia.Value = entity.PaisId;
            pProvincia.DbType = DbType.Int32;
            cmd.Parameters.Add(pProvincia);
            
            var result = await cmd.ExecuteScalarAsync(cancellationToken);
            if(result!=null && result !=DBNull.Value)
                entity.Id = Convert.ToInt32(result);
            return entity.Id;
        }
    }
}
