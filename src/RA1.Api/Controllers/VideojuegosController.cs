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

    /// <summary>Alta de un videojuego. El Id lo asigna la base de datos; el que se envíe se ignora.</summary>
    [HttpPost]
    [ProducesResponseType<VideojuegoDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<VideojuegoDto>> Crear(VideojuegoDto dto, CancellationToken ct)
    {
        dto = Normalizar(dto);
        Validar(dto);
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var creado = await repositorio.CrearAsync((dto with { Id = 0 }).AEntidad(), ct);
        return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, creado.ADto());
    }

    /// <summary>Edición completa de un videojuego.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(int id, VideojuegoDto dto, CancellationToken ct)
    {
        dto = Normalizar(dto);
        Validar(dto);
        if (dto.Id != 0 && dto.Id != id)
            ModelState.AddModelError(nameof(dto.Id), "El Id del cuerpo no coincide con el de la ruta.");
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var actualizado = await repositorio.ActualizarAsync((dto with { Id = id }).AEntidad(), ct);
        return actualizado ? NoContent() : NotFound();
    }

    /// <summary>Borrado de un videojuego.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct) =>
        await repositorio.EliminarAsync(id, ct) ? NoContent() : NotFound();

    /// <summary>Recorta los textos y convierte en null los opcionales que llegan vacíos.</summary>
    private static VideojuegoDto Normalizar(VideojuegoDto dto) => dto with
    {
        Nombre = dto.Nombre.Trim(),
        Genero = string.IsNullOrWhiteSpace(dto.Genero) ? null : dto.Genero.Trim(),
        Editora = string.IsNullOrWhiteSpace(dto.Editora) ? null : dto.Editora.Trim()
    };

    /// <summary>Comprueba los límites de las columnas para responder 400 y no un error de MySQL.</summary>
    private void Validar(VideojuegoDto dto)
    {
        if (dto.Nombre.Length is 0 or > 200)
            ModelState.AddModelError(nameof(dto.Nombre), "El nombre es obligatorio y admite hasta 200 caracteres.");
        if (dto.Anio is < 1950 or > 2100)
            ModelState.AddModelError(nameof(dto.Anio), "El año debe estar entre 1950 y 2100.");
        if (dto.Genero?.Length > 30)
            ModelState.AddModelError(nameof(dto.Genero), "El género admite hasta 30 caracteres.");
        if (dto.Editora?.Length > 100)
            ModelState.AddModelError(nameof(dto.Editora), "La editora admite hasta 100 caracteres.");

        ValidarVentas(nameof(dto.VentasNA), dto.VentasNA);
        ValidarVentas(nameof(dto.VentasEU), dto.VentasEU);
        ValidarVentas(nameof(dto.VentasJP), dto.VentasJP);
        ValidarVentas(nameof(dto.VentasOtras), dto.VentasOtras);
        ValidarVentas(nameof(dto.VentasGlobales), dto.VentasGlobales);
    }

    private void ValidarVentas(string campo, decimal valor)
    {
        // Las columnas son decimal(8,2): seis cifras enteras y dos decimales.
        if (valor is < 0m or > 999_999.99m)
            ModelState.AddModelError(campo, "Las ventas deben estar entre 0 y 999999,99 millones.");
    }
}
