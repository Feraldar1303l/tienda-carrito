using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GestionTiendas.Data.Inicializacion;

public sealed partial class InicializadorBaseDatos(
    GestionTiendasContext contexto,
    ILogger<InicializadorBaseDatos> logger)
{
    private const int MaximoIntentos = 12;
    private static readonly TimeSpan Espera = TimeSpan.FromSeconds(3);

    public async Task EjecutarAsync(CancellationToken ct = default)
    {
        await MigrarAsync(ct);

        if (await contexto.Clientes.AnyAsync(ct))
            return;

        await CargarDatosPruebaAsync(ct);
        logger.LogInformation("Datos de prueba cargados.");
    }

    private async Task MigrarAsync(CancellationToken ct)
    {
        for (var intento = 1; ; intento++)
        {
            try
            {
                await contexto.Database.MigrateAsync(ct);
                return;
            }
            catch (SqlException ex) when (intento < MaximoIntentos)
            {
                logger.LogWarning("La base de datos aún no está lista (intento {Intento} de {Maximo}): {Mensaje}",
                    intento, MaximoIntentos, ex.Message);
                await Task.Delay(Espera, ct);
            }
        }
    }

    private async Task CargarDatosPruebaAsync(CancellationToken ct)
    {
        await using var recurso = typeof(InicializadorBaseDatos).Assembly.GetManifestResourceStream("SeedData.sql")!;
        using var lector = new StreamReader(recurso);
        var script = await lector.ReadToEndAsync(ct);

        await using var transaccion = await contexto.Database.BeginTransactionAsync(ct);
        foreach (var lote in SeparadorGo().Split(script).Select(l => l.Trim()))
        {
            if (lote.Length == 0 || InstruccionUse().IsMatch(lote))
                continue;

            await contexto.Database.ExecuteSqlRawAsync(lote.Replace("{", "{{").Replace("}", "}}"), ct);
        }
        await transaccion.CommitAsync(ct);
    }

    [GeneratedRegex(@"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)]
    private static partial Regex SeparadorGo();

    [GeneratedRegex(@"^\s*USE\s+\[?\w+\]?\s*;?\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)]
    private static partial Regex InstruccionUse();
}
