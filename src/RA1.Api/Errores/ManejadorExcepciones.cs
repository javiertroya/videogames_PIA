using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace RA1.Api.Errores;

/// <summary>
/// Manejador global: registra cualquier excepción no controlada y responde con un
/// ProblemDetails, sin mostrar detalles internos al cliente fuera de desarrollo.
/// </summary>
public class ManejadorExcepciones(
    IProblemDetailsService problemDetails,
    IHostEnvironment entorno,
    ILogger<ManejadorExcepciones> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception excepcion, CancellationToken ct)
    {
        // El cliente cerró la conexión o canceló la petición: no es un error del servidor.
        if (excepcion is OperationCanceledException && contexto.RequestAborted.IsCancellationRequested)
        {
            contexto.Response.StatusCode = StatusCodes.Status499ClientClosedRequest;
            return true;
        }

        logger.LogError(excepcion, "Error no controlado en {Metodo} {Ruta}",
            contexto.Request.Method, contexto.Request.Path);

        contexto.Response.StatusCode = StatusCodes.Status500InternalServerError;

        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = contexto,
            Exception = excepcion,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Error interno del servidor",
                Detail = entorno.IsDevelopment()
                    ? excepcion.Message
                    : "Se ha producido un error inesperado."
            }
        });
    }
}
