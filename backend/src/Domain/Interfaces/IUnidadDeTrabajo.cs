namespace PruebaTecnicaInter.Domain.Interfaces;

public interface IUnidadDeTrabajo
{
    Task<int> GuardarCambiosAsync(CancellationToken cancellationToken = default);
    Task IniciarTransaccionAsync(CancellationToken cancellationToken = default);
    Task ConfirmarTransaccionAsync(CancellationToken cancellationToken = default);
    Task RevertirTransaccionAsync(CancellationToken cancellationToken = default);
}
