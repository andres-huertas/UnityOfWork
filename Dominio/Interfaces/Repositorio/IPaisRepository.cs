using Dominio.Entidades;

namespace Dominio.Interfaces.Repositorio
{
    public interface IPaisRepository
    {
        Task<int> AddAsync(Pais entity, CancellationToken cancellationToken);
    }
}
