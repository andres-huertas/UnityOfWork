using Aplicacion.DTO;

namespace Aplicacion.Interfaces
{
    public interface IUbicacionService
    {
        Task RegistrarTodo(UbicacionDto dto, CancellationToken cancellationToken);
    }
}
