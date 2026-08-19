using PruebaTecnicaInter.Application.DTOs;

namespace PruebaTecnicaInter.Application.Interfaces;

public interface IMateriaServicio
{
    Task<IEnumerable<MateriaDto>> ObtenerTodasAsync(CancellationToken cancellationToken = default);
    Task<MateriaDto> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
}

public interface IProfesorServicio
{
    Task<IEnumerable<ProfesorDto>> ObtenerTodosAsync(CancellationToken cancellationToken = default);
    Task<ProfesorDto> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
}
