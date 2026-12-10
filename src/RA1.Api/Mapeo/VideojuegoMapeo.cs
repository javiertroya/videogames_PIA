using RA1.Contracts;
using RA1.Domain.Entidades;
using RA1.Domain.Repositorios;

namespace RA1.Api.Mapeo;

/// <summary>Conversión entre las entidades del dominio y los DTOs que viajan por la API.</summary>
public static class VideojuegoMapeo
{
    public static VideojuegoDto ADto(this Videojuego v) => new(
        v.Id, v.Nombre, v.Anio, v.Genero, v.Editora,
        v.VentasNA, v.VentasEU, v.VentasJP, v.VentasOtras, v.VentasGlobales);

    public static Videojuego AEntidad(this VideojuegoDto dto) => new()
    {
        Id = dto.Id,
        Nombre = dto.Nombre,
        Anio = dto.Anio,
        Genero = dto.Genero,
        Editora = dto.Editora,
        VentasNA = dto.VentasNA,
        VentasEU = dto.VentasEU,
        VentasJP = dto.VentasJP,
        VentasOtras = dto.VentasOtras,
        VentasGlobales = dto.VentasGlobales
    };

    public static PaginaDto<VideojuegoDto> ADto(this PaginaResultado<Videojuego> pagina) => new(
        pagina.Elementos.Select(v => v.ADto()).ToList(),
        pagina.Pagina, pagina.Tamano, pagina.Total, pagina.TotalPaginas);
}
