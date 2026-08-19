using PruebaTecnicaInter.Domain.Entidades;

namespace PruebaTecnicaInter.Domain.Interfaces;

public interface IEstudianteRepositorio
{
    Task<IEnumerable<Estudiante>> ObtenerTodosAsync(CancellationToken cancellationToken = default);
    Task<Estudiante?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Estudiante?> ObtenerPorIdConInscripcionesAsync(int id, CancellationToken cancellationToken = default);
    Task<Estudiante?> ObtenerPorCorreoAsync(string correo, CancellationToken cancellationToken = default);
    Task<Estudiante?> ObtenerPorNumeroDocumentoAsync(string numeroDocumento, CancellationToken cancellationToken = default);
    Task<Estudiante> AgregarAsync(Estudiante estudiante, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Estudiante estudiante, CancellationToken cancellationToken = default);
    Task EliminarAsync(Estudiante estudiante, CancellationToken cancellationToken = default);
    Task<bool> ExisteAsync(int id, CancellationToken cancellationToken = default);
}
