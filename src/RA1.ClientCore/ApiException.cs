
using System.Net;

namespace RA1.ClientCore;

/// <summary>
/// Excepción personalizada para los errores devueltos por RA1.Api.
/// </summary>
public class ApiException : Exception
{
    public HttpStatusCode EstadoCodigo { get; }

    public ApiException(HttpStatusCode estadoCodigo, string mensaje)
        : base(mensaje)
    {
        EstadoCodigo = estadoCodigo;
    }
}
