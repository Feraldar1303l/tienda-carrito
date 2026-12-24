namespace GestionTiendas.Business.Repositorios;

public interface IUnidadTrabajo
{
    Task GuardarAsync(CancellationToken ct = default);

    Task EjecutarEnTransaccionAsync(Func<Task> operacion, CancellationToken ct = default);
}
