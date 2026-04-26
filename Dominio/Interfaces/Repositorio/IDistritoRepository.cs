using Dominio.Entidades;

namespace Dominio.Interfaces.Repositorio
{
    public interface IDistritoRepository
    {
        Task<int> AddAsync(Distrito entity, CancellationToken cancellationToken);
    }
}
