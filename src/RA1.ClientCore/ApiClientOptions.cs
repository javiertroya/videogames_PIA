namespace RA1.ClientCore;

/// <summary>
/// Configuración común de los clientes (consola, WPF, MAUI). El ApiClient tipado y el
/// manejador que añade "Authorization: Bearer" llegan en la fase 5.
/// </summary>
public class ApiClientOptions
{
    /// <summary>URL base de la API. En el emulador Android usar http://10.0.2.2:5078.</summary>
    public string BaseUrl { get; set; } = "http://localhost:5078";
}
