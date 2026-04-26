using Aplicacion.DTO;
using Aplicacion.Interfaces;
using Dominio.Entidades;
using Dominio.Interfaces;
using Dominio.Interfaces.Repositorio;

namespace Aplicacion.Servicios
{
    public class UbicacionService: IUbicacionService
    {
        private readonly IUnitOfWork _uow;
        private readonly IPaisRepository _paisRepo;
        private readonly IProvinciaRepository _provRepo;
        private readonly IDistritoRepository _distRepo;

        public UbicacionService(IUnitOfWork uow, IPaisRepository paisRepo, IProvinciaRepository provRepo, IDistritoRepository distRepo)
        {
            _uow = uow;
            _paisRepo = paisRepo;
            _provRepo = provRepo;
            _distRepo = distRepo;
        }

        public async Task RegistrarTodo(UbicacionDto dto, CancellationToken cancellationToken)
        {
            await _uow.BeginTransactionAsync();
            try
            {
                var paisId = await _paisRepo.AddAsync(new Pais { Nombre = dto.NombrePais }, cancellationToken);

                var provinciaId = await _provRepo.AddAsync(new Provincia
                {
                    Nombre = dto.NombreProvincia,
                    PaisId = paisId
                }, cancellationToken);

                await _distRepo.AddAsync(new Distrito
                {
                    Nombre = dto.NombreDistrito,
                    ProvinciaId = provinciaId // Asumiendo que el ID de provincia es el mismo que el de país para este ejemplo
                }, cancellationToken);

                await _uow.CommitAsync();
            }
            catch
            {
                await _uow.RollbackAsync();
                throw;
            }
        }
    }
}
