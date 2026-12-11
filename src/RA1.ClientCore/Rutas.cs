
namespace RA1.ClientCore;

/// <summary>
/// Contiene las rutas de los endpoints de RA1.Api.
/// </summary>
public static class Rutas
{
    // Autenticación
    public const string Login = "api/auth/login";
    public const string Registro = "api/auth/registro";

    // Videojuegos
    public const string Videojuegos = "api/videojuegos";
    public const string ObtenerVideojuego = "api/videojuegos/{0}";

    // Importación
    public const string Importar = "api/importacion";
    public const string Migrar = "api/importacion/migrar";

    // Configuración
    public const string Configuracion = "api/configuracion";

    // Chat
    public const string Consultar = "api/mcp/consulta";
    public const string Herramientas = "api/mcp/herramientas";
}
