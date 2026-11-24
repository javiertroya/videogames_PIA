namespace RA1.Domain.Entidades;

/// <summary>
/// Una fila del dataset "Video Games Sales" (Video_Games_Sales_as_at_22_Dec_2016.csv).
/// Ventas en millones de unidades.
/// </summary>
public class Videojuego
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    /// <summary>Categórica: PS2, Wii, PC...</summary>
    public string Plataforma { get; set; } = string.Empty;

    /// <summary>Year_of_Release; null cuando el CSV trae "N/A".</summary>
    public int? Anio { get; set; }

    /// <summary>Categórica: Action, Sports...</summary>
    public string? Genero { get; set; }

    /// <summary>Categórica.</summary>
    public string? Editora { get; set; }

    public decimal VentasNA { get; set; }
    public decimal VentasEU { get; set; }
    public decimal VentasJP { get; set; }
    public decimal VentasOtras { get; set; }
    public decimal VentasGlobales { get; set; }

    /// <summary>Critic_Score (0-100).</summary>
    public int? NotaCritica { get; set; }
    public int? NumCriticas { get; set; }

    /// <summary>User_Score (0-10); null cuando el CSV trae "tbd".</summary>
    public decimal? NotaUsuarios { get; set; }
    public int? NumUsuarios { get; set; }

    /// <summary>Categórica.</summary>
    public string? Desarrollador { get; set; }

    /// <summary>Categórica ordinal (ESRB): E, E10+, T, M...</summary>
    public string? Rating { get; set; }
}
