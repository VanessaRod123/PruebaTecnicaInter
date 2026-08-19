using Microsoft.EntityFrameworkCore;
using PruebaTecnicaInter.Domain.Entidades;
using PruebaTecnicaInter.Domain.Interfaces;
using PruebaTecnicaInter.Infrastructure.Contexto;

namespace PruebaTecnicaInter.Infrastructure.Repositorios;

public class ProfesorRepositorio : IProfesorRepositorio
{
    private readonly ApplicationDbContext _context;

    public ProfesorRepositorio(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Profesor>> ObtenerTodosConMateriasAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Profesores
            .AsNoTracking()
            .Include(p => p.Materias)
            .OrderBy(p => p.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Profesor?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Profesores
            .Include(p => p.Materias)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task AgregarRangoAsync(IEnumerable<Profesor> profesores, CancellationToken cancellationToken = default)
    {
        await _context.Profesores.AddRangeAsync(profesores, cancellationToken);
    }

    public async Task<int> ContarAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Profesores.CountAsync(cancellationToken);
    }
}
