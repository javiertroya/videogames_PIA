using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RA1.Api.Mapeo;
using RA1.Contracts;
using RA1.Domain.Repositorios;

namespace RA1.Api.Controllers;

/// <summary>Gestión de videojuegos. Todas las acciones exigen un token JWT válido.</summary>
[ApiController]
[Authorize]
[Route("api/videojuegos")]
public class VideojuegosController(IVideojuegoRepositorio repositorio) : ControllerBase
{
    /// <summary>Lista paginada; el texto busca en nombre, género y editora.</summary>
    [HttpGet]
    [ProducesResponseType<PaginaDto<VideojuegoDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginaDto<VideojuegoDto>>> Listar(
        [FromQuery, Range(1, 100_000)] int pagina = 1,
        [FromQuery, Range(1, 200)] int tamano = 50,
        [FromQuery] string? texto = null,
        CancellationToken ct = default)
    {
        var resultado = await repositorio.ListarAsync(pagina, tamano, texto, ct);
        return Ok(resultado.ADto());
    }

    /// <summary>Detalle de un videojuego.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<VideojuegoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VideojuegoDto>> Obtener(int id, CancellationToken ct)
    {
        var videojuego = await repositorio.ObtenerAsync(id, ct);
        return videojuego is null ? NotFound() : Ok(videojuego.ADto());
    }
}
