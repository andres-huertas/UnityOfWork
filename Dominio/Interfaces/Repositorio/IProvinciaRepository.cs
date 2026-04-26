using Dominio.Entidades;

namespace Dominio.Interfaces.Repositorio
{
    public interface IProvinciaRepository
    {
        Task<int> AddAsync(Provincia entity, CancellationToken cancellationToken);
    }
}
