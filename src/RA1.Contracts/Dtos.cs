namespace RA1.Contracts;

// DTOs compartidos entre la API y los tres clientes (consola, WPF y MAUI).

public record LoginRequest(string NombreUsuario, string Password);

public record RegistroRequest(string NombreUsuario, string Password);

public record TokenResponse(string Token, DateTime Expira, string NombreUsuario, string Rol);

public record VideojuegoDto(
    int Id,
    string Nombre,
    string Plataforma,
    int? Anio,
    string? Genero,
    string? Editora,
    decimal VentasNA,
    decimal VentasEU,
    decimal VentasJP,
    decimal VentasOtras,
    decimal VentasGlobales,
    int? NotaCritica,
    int? NumCriticas,
    decimal? NotaUsuarios,
    int? NumUsuarios,
    string? Desarrollador,
    string? Rating);

public record PaginaDto<T>(IReadOnlyList<T> Elementos, int Pagina, int Tamano, int Total, int TotalPaginas);

public enum DestinoImportacion { Memoria, MySql }

public record ImportacionResultado(DestinoImportacion Destino, int Insertadas, int Descartadas, TimeSpan Duracion);

public record ConfiguracionDto(string ModoPersistencia, string Enrutador);

public record ConsultaRequest(string Pregunta);

/// <param name="Ruta">"Reglas" o "LLM": qué enrutador resolvió la consulta.</param>
public record ConsultaResponse(string Respuesta, string Ruta);
