namespace RA1.Domain.Entidades;

/// <summary>
/// Una fila del dataset "Video Games Sales" de Kaggle, fichero PS4_GamesSales.csv
/// (juegos de PS4, 2013-2018). Ventas en millones de unidades.
/// </summary>
public class Videojuego
{
    public int Id { get; set; }

    /// <summary>Columna Game.</summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>Columna Year; null cuando el CSV trae "N/A" o vacío (209 de 1.034 filas).</summary>
    public int? Anio { get; set; }

    /// <summary>Categórica (Genre): Action, Shooter, Sports...</summary>
    public string? Genero { get; set; }

    /// <summary>Categórica (Publisher).</summary>
    public string? Editora { get; set; }

    /// <summary>Columna North America.</summary>
    public decimal VentasNA { get; set; }

    /// <summary>Columna Europe.</summary>
    public decimal VentasEU { get; set; }

    /// <summary>Columna Japan.</summary>
    public decimal VentasJP { get; set; }

    /// <summary>Columna Rest of World.</summary>
    public decimal VentasOtras { get; set; }

    /// <summary>Columna Global.</summary>
    public decimal VentasGlobales { get; set; }
}
