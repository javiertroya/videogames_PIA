namespace RA1.Domain.Entidades;

public class Usuario
{
    public int Id { get; set; }

    public string NombreUsuario { get; set; } = string.Empty;

    /// <summary>Hash generado con PasswordHasher&lt;Usuario&gt;; nunca la contraseña en claro.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>"Admin" o "Usuario".</summary>
    public string Rol { get; set; } = Roles.Usuario;

    public DateTime FechaAlta { get; set; } = DateTime.UtcNow;
}

public static class Roles
{
    public const string Admin = "Admin";
    public const string Usuario = "Usuario";
}
