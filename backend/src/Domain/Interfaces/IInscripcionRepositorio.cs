using PruebaTecnicaInter.Domain.Entidades;

namespace PruebaTecnicaInter.Domain.Interfaces;

public interface IInscripcionRepositorio
{
    Task<IEnumerable<Inscripcion>> ObtenerPorEstudianteIdAsync(int estudianteId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Inscripcion>> ObtenerPorMateriaIdAsync(int materiaId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Inscripcion>> ObtenerCompanerosDeEstudianteAsync(int estudianteId, CancellationToken cancellationToken = default);
    Task AgregarRangoAsync(IEnumerable<Inscripcion> inscripciones, CancellationToken cancellationToken = default);
    Task EliminarRangoAsync(IEnumerable<Inscripcion> inscripciones, CancellationToken cancellationToken = default);
    Task<int> ContarAsync(CancellationToken cancellationToken = default);
}
