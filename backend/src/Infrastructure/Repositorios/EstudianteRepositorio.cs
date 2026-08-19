using Microsoft.EntityFrameworkCore;
using PruebaTecnicaInter.Domain.Entidades;
using PruebaTecnicaInter.Domain.Interfaces;
using PruebaTecnicaInter.Infrastructure.Contexto;

namespace PruebaTecnicaInter.Infrastructure.Repositorios;

public class EstudianteRepositorio : IEstudianteRepositorio
{
    private readonly ApplicationDbContext _context;

    public EstudianteRepositorio(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Estudiante>> ObtenerTodosAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Estudiantes
            .AsNoTracking()
            .Include(e => e.Inscripciones)
                .ThenInclude(i => i.Materia)
                    .ThenInclude(m => m.Profesor)
            .OrderByDescending(e => e.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Estudiante?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Estudiantes
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<Estudiante?> ObtenerPorIdConInscripcionesAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Estudiantes
            .Include(e => e.Inscripciones)
                .ThenInclude(i => i.Materia)
                    .ThenInclude(m => m.Profesor)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<Estudiante?> ObtenerPorCorreoAsync(string correo, CancellationToken cancellationToken = default)
    {
        return await _context.Estudiantes
            .FirstOrDefaultAsync(e => e.Correo.ToLower() == correo.ToLower(), cancellationToken);
    }

    public async Task<Estudiante?> ObtenerPorNumeroDocumentoAsync(string numeroDocumento, CancellationToken cancellationToken = default)
    {
        return await _context.Estudiantes
            .FirstOrDefaultAsync(e => e.NumeroDocumento == numeroDocumento, cancellationToken);
    }

    public async Task<Estudiante> AgregarAsync(Estudiante estudiante, CancellationToken cancellationToken = default)
    {
        await _context.Estudiantes.AddAsync(estudiante, cancellationToken);
        return estudiante;
    }

    public Task ActualizarAsync(Estudiante estudiante, CancellationToken cancellationToken = default)
    {
        _context.Estudiantes.Update(estudiante);
        return Task.CompletedTask;
    }

    public Task EliminarAsync(Estudiante estudiante, CancellationToken cancellationToken = default)
    {
        _context.Estudiantes.Remove(estudiante);
        return Task.CompletedTask;
    }

    public async Task<bool> ExisteAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Estudiantes.AnyAsync(e => e.Id == id, cancellationToken);
    }
}
