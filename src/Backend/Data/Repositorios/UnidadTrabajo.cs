using GestionTiendas.Business.Excepciones;
using GestionTiendas.Business.Repositorios;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GestionTiendas.Data.Repositorios;

internal sealed class UnidadTrabajo(GestionTiendasContext contexto) : IUnidadTrabajo
{
    private const int IndiceUnicoDuplicado = 2601;
    private const int LlaveUnicaDuplicada = 2627;

    public async Task GuardarAsync(CancellationToken ct = default)
    {
        try
        {
            await contexto.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictoException("La información cambió mientras se procesaba. Actualiza e intenta de nuevo.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: IndiceUnicoDuplicado or LlaveUnicaDuplicada })
        {
            throw new ConflictoException("Ya existe un registro con esos datos.");
        }
    }

    public async Task EjecutarEnTransaccionAsync(Func<Task> operacion, CancellationToken ct = default)
    {
        await using var transaccion = await contexto.Database.BeginTransactionAsync(ct);
        await operacion();
        await transaccion.CommitAsync(ct);
    }
}
