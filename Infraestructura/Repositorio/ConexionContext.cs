using Dominio.Configuracion;
using Dominio.Interfaces.Repositorio;
using Microsoft.Extensions.Options;

namespace Infraestructura.Repositorio
{
    public class ConexionContext : IConexion
    {
        private readonly string _conexionDB;
        public ConexionContext(IOptions<SqlConfig> options)
        {
            var config = options.Value;
            _conexionDB = config.ConexionDB;
        }
        public string GetMainConnectionString()
        {
            return _conexionDB;
        }
    }
}
