using System.ComponentModel.DataAnnotations;

namespace RA1.Infrastructure.Opciones;

// Clases del patrón Options. Cada una se enlaza a su sección de appsettings.json en
// Program.cs con AddOptions<T>().Bind(...).ValidateDataAnnotations().ValidateOnStart().

public class PersistenciaOptions
{
    public const string Seccion = "Persistencia";

    /// <summary>"Memoria" (DataSet) o "MySql" (EF Core).</summary>
    [Required, RegularExpression("^(Memoria|MySql)$")]
    public string Modo { get; set; } = "MySql";

    [Required]
    public string RutaXmlMemoria { get; set; } = "data/memoria.xml";
}

public class ImportacionOptions
{
    public const string Seccion = "Importacion";

    [Required]
    public string RutaCsv { get; set; } = "data/PS4_GamesSales.csv";

    /// <summary>
    /// Página de códigos del CSV. PS4_GamesSales.csv está en Mac Roman (10000), no en UTF-8,
    /// y sus líneas terminan en '\r'. Antes de usarla: Encoding.RegisterProvider(CodePagesEncodingProvider.Instance).
    /// </summary>
    public int CodigoPaginaCsv { get; set; } = 10000;

    [Range(100, 10000)]
    public int TamanoLote { get; set; } = 1000;
}

public class JwtOptions
{
    public const string Seccion = "Jwt";

    [Required] public string Emisor { get; set; } = string.Empty;
    [Required] public string Audiencia { get; set; } = string.Empty;

    /// <summary>Mínimo 32 caracteres. En desarrollo va en user-secrets; nunca en GitHub.</summary>
    [Required, MinLength(32)]
    public string Clave { get; set; } = string.Empty;

    [Range(1, 1440)]
    public int MinutosValidez { get; set; } = 60;
}

public class McpOptions
{
    public const string Seccion = "Mcp";

    /// <summary>"Reglas", "Llm" o "Hibrido" (reglas primero y LLM si ninguna casa).</summary>
    [Required, RegularExpression("^(Reglas|Llm|Hibrido)$")]
    public string Enrutador { get; set; } = "Hibrido";

    [Required]
    public string RutaServidor { get; set; } = string.Empty;
}

public class LlmOptions
{
    public const string Seccion = "Llm";

    [Required, Url]
    public string BaseUrl { get; set; } = "http://localhost:1234/v1";

    [Required]
    public string Modelo { get; set; } = string.Empty;

    [Range(5, 600)]
    public int TimeoutSegundos { get; set; } = 60;
}
