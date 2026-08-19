using Microsoft.EntityFrameworkCore.Storage;
using PruebaTecnicaInter.Domain.Interfaces;
using PruebaTecnicaInter.Infrastructure.Contexto;

namespace PruebaTecnicaInter.Infrastructure.Repositorios;

public class UnidadDeTrabajo : IUnidadDeTrabajo
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaccionActual;

    public UnidadDeTrabajo(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> GuardarCambiosAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task IniciarTransaccionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaccionActual != null)
        {
            return;
        }

        _transaccionActual = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task ConfirmarTransaccionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            if (_transaccionActual != null)
            {
                await _transaccionActual.CommitAsync(cancellationToken);
            }
        }
        catch
        {
            await RevertirTransaccionAsync(cancellationToken);
            throw;
        }
        finally
        {
            if (_transaccionActual != null)
            {
                await _transaccionActual.DisposeAsync();
                _transaccionActual = null;
            }
        }
    }

    public async Task RevertirTransaccionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (_transaccionActual != null)
            {
                await _transaccionActual.RollbackAsync(cancellationToken);
            }
        }
        finally
        {
            if (_transaccionActual != null)
            {
                await _transaccionActual.DisposeAsync();
                _transaccionActual = null;
            }
        }
    }
}
