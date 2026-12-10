
namespace RA1.ClientCore;

/// <summary>
/// Almacena el token de autenticación del usuario.
/// </summary>
public class AlmacenToken
{
    /// <summary>
    /// Token JWT del usuario autenticado.
    /// </summary>
    public string? Token { get; private set; }

    /// <summary>
    /// Guarda un nuevo token de autenticación.
    /// </summary>
    public void GuardarToken(string token)
    {
        Token = token;
    }

    /// <summary>
    /// Elimina el token almacenado.
    /// </summary>
    public void EliminarToken()
    {
        Token = null;
    }
}
