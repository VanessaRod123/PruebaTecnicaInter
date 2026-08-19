using PruebaTecnicaInter.Application.DTOs;

namespace PruebaTecnicaInter.Application.Interfaces;

public interface IEstudianteServicio
{
    Task<IEnumerable<EstudianteDto>> ObtenerTodosAsync(CancellationToken cancellationToken = default);
    Task<EstudianteDto> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<EstudianteDto> CrearAsync(CrearEstudianteDto dto, CancellationToken cancellationToken = default);
    Task<EstudianteDto> ActualizarAsync(int id, ActualizarEstudianteDto dto, CancellationToken cancellationToken = default);
    Task EliminarAsync(int id, CancellationToken cancellationToken = default);
    Task<RespuestaCompanerosEstudianteDto> ObtenerCompanerosAsync(int estudianteId, CancellationToken cancellationToken = default);
}
