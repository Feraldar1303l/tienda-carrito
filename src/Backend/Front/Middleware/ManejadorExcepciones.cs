using GestionTiendas.Business.Excepciones;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace GestionTiendas.Front.Middleware;

internal sealed class ManejadorExcepciones(ILogger<ManejadorExcepciones> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception excepcion, CancellationToken ct)
    {
        if (excepcion is OperationCanceledException && http.RequestAborted.IsCancellationRequested)
            return true;

        var problema = excepcion switch
        {
            ValidacionException ex => new ValidationProblemDetails(
                new Dictionary<string, string[]> { [ex.Campo] = [ex.Message] })
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Datos no válidos",
                Detail = ex.Message
            },
            CredencialesInvalidasException ex => Problema(StatusCodes.Status401Unauthorized, "No autorizado", ex.Message),
            NoEncontradoException ex => Problema(StatusCodes.Status404NotFound, "No encontrado", ex.Message),
            ConflictoException ex => Problema(StatusCodes.Status409Conflict, "Conflicto", ex.Message),
            _ => Problema(StatusCodes.Status500InternalServerError, "Error interno", "Ocurrió un error inesperado.")
        };

        if (problema.Status == StatusCodes.Status500InternalServerError)
            logger.LogError(excepcion, "Error no controlado en {Metodo} {Ruta}", http.Request.Method, http.Request.Path);

        http.Response.StatusCode = problema.Status!.Value;
        await http.Response.WriteAsJsonAsync(problema, problema.GetType(), options: null, "application/problem+json", ct);
        return true;
    }

    private static ProblemDetails Problema(int estado, string titulo, string detalle) =>
        new() { Status = estado, Title = titulo, Detail = detalle };
}
