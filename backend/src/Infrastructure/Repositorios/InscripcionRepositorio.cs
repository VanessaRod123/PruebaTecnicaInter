using Microsoft.EntityFrameworkCore;
using PruebaTecnicaInter.Domain.Entidades;
using PruebaTecnicaInter.Domain.Interfaces;
using PruebaTecnicaInter.Infrastructure.Contexto;

namespace PruebaTecnicaInter.Infrastructure.Repositorios;

public class InscripcionRepositorio : IInscripcionRepositorio
{
    private readonly ApplicationDbContext _context;

    public InscripcionRepositorio(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Inscripcion>> ObtenerPorEstudianteIdAsync(int estudianteId, CancellationToken cancellationToken = default)
    {
        return await _context.Inscripciones
            .Include(i => i.Materia)
            .Where(i => i.EstudianteId == estudianteId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Inscripcion>> ObtenerPorMateriaIdAsync(int materiaId, CancellationToken cancellationToken = default)
    {
        return await _context.Inscripciones
            .Include(i => i.Estudiante)
            .Where(i => i.MateriaId == materiaId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Inscripcion>> ObtenerCompanerosDeEstudianteAsync(int estudianteId, CancellationToken cancellationToken = default)
    {
        // 1. Obtener los IDs de las materias en las que está inscrito el estudiante
        var materiasIds = await _context.Inscripciones
            .Where(i => i.EstudianteId == estudianteId)
            .Select(i => i.MateriaId)
            .ToListAsync(cancellationToken);

        if (!materiasIds.Any())
        {
            return Enumerable.Empty<Inscripcion>();
        }

        // 2. Obtener las inscripciones de otros estudiantes en esas mismas materias
        return await _context.Inscripciones
            .AsNoTracking()
            .Include(i => i.Estudiante)
            .Include(i => i.Materia)
                .ThenInclude(m => m.Profesor)
            .Where(i => materiasIds.Contains(i.MateriaId) && i.EstudianteId != estudianteId)
            .ToListAsync(cancellationToken);
    }

    public async Task AgregarRangoAsync(IEnumerable<Inscripcion> inscripciones, CancellationToken cancellationToken = default)
    {
        await _context.Inscripciones.AddRangeAsync(inscripciones, cancellationToken);
    }

    public Task EliminarRangoAsync(IEnumerable<Inscripcion> inscripciones, CancellationToken cancellationToken = default)
    {
        _context.Inscripciones.RemoveRange(inscripciones);
        return Task.CompletedTask;
    }

    public async Task<int> ContarAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Inscripciones.CountAsync(cancellationToken);
    }
}
