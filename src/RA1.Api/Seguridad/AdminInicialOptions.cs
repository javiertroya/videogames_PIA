using System.ComponentModel.DataAnnotations;

namespace RA1.Api.Seguridad;

/// <summary>Usuario administrador que se crea al arrancar si todavía no existe.</summary>
public class AdminInicialOptions
{
    public const string Seccion = "AdminInicial";

    [Required, StringLength(50, MinimumLength = 3)]
    public string NombreUsuario { get; set; } = "admin";

    /// <summary>Va en user-secrets o en una variable de entorno; nunca en GitHub.</summary>
    [MinLength(8)]
    public string? Password { get; set; }
}
