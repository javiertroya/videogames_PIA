
namespace RA1.ClientCore;

/// <summary>
/// Configuración común de los clientes (consola, WPF y MAUI).
/// </summary>
public class ApiClientOptions
{
    /// <summary>
    /// URL base de la API.
    /// En el emulador Android utilizar http://10.0.2.2:5078.
    /// </summary>
    public string BaseUrl { get; set; } = "http://localhost:5078";

    /// <summary>
    /// Indica si se utiliza el cliente simulado.
    /// </summary>
    public bool UsarClienteSimulado { get; set; }
}
