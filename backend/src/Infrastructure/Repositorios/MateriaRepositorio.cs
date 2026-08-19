using Microsoft.EntityFrameworkCore;
using PruebaTecnicaInter.Domain.Entidades;
using PruebaTecnicaInter.Domain.Interfaces;
using PruebaTecnicaInter.Infrastructure.Contexto;

namespace PruebaTecnicaInter.Infrastructure.Repositorios;

public class MateriaRepositorio : IMateriaRepositorio
{
    private readonly ApplicationDbContext _context;

    public MateriaRepositorio(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Materia>> ObtenerTodasConProfesoresAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Materias
            .AsNoTracking()
            .Include(m => m.Profesor)
            .OrderBy(m => m.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Materia?> ObtenerPorIdConProfesorAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Materias
            .Include(m => m.Profesor)
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Materia>> ObtenerPorIdsConProfesoresAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
    {
        return await _context.Materias
            .Include(m => m.Profesor)
            .Where(m => ids.Contains(m.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExisteAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Materias.AnyAsync(m => m.Id == id, cancellationToken);
    }

    public async Task AgregarRangoAsync(IEnumerable<Materia> materias, CancellationToken cancellationToken = default)
    {
        await _context.Materias.AddRangeAsync(materias, cancellationToken);
    }

    public async Task<int> ContarAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Materias.CountAsync(cancellationToken);
    }
}
