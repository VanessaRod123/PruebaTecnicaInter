using PruebaTecnicaInter.Domain.Entidades;

namespace PruebaTecnicaInter.Domain.Interfaces;

public interface IMateriaRepositorio
{
    Task<IEnumerable<Materia>> ObtenerTodasConProfesoresAsync(CancellationToken cancellationToken = default);
    Task<Materia?> ObtenerPorIdConProfesorAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Materia>> ObtenerPorIdsConProfesoresAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);
    Task<bool> ExisteAsync(int id, CancellationToken cancellationToken = default);
    Task AgregarRangoAsync(IEnumerable<Materia> materias, CancellationToken cancellationToken = default);
    Task<int> ContarAsync(CancellationToken cancellationToken = default);
}
