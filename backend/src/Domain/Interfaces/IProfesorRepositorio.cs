using PruebaTecnicaInter.Domain.Entidades;

namespace PruebaTecnicaInter.Domain.Interfaces;

public interface IProfesorRepositorio
{
    Task<IEnumerable<Profesor>> ObtenerTodosConMateriasAsync(CancellationToken cancellationToken = default);
    Task<Profesor?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task AgregarRangoAsync(IEnumerable<Profesor> profesores, CancellationToken cancellationToken = default);
    Task<int> ContarAsync(CancellationToken cancellationToken = default);
}
