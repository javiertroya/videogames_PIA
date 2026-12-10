using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RA1.Api.Mcp;
using RA1.Contracts;

namespace RA1.Api.Controllers;

/// <summary>Consultas en lenguaje natural mediante el servidor MCP.</summary>
[ApiController]
[Authorize]
[Route("api/mcp")]
public class McpController(ClienteMcp cliente, IEnrutadorConsultas enrutador) : ControllerBase
{
    private const int LongitudMaximaPregunta = 500;

    /// <summary>Responde una pregunta sobre los juegos. El campo ruta indica qué enrutador la ha resuelto.</summary>
    [HttpPost("consulta")]
    [ProducesResponseType<ConsultaResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ConsultaResponse>> Consultar(ConsultaRequest peticion, CancellationToken ct)
    {
        var pregunta = peticion.Pregunta.Trim();
        if (pregunta.Length is 0 or > LongitudMaximaPregunta)
        {
            ModelState.AddModelError(nameof(peticion.Pregunta), $"La pregunta debe tener entre 1 y {LongitudMaximaPregunta} caracteres.");
            return ValidationProblem(ModelState);
        }

        var respuesta = await enrutador.ResolverAsync(pregunta, ct);
        return Ok(respuesta ?? new ConsultaResponse(
            "No sé responder a esa pregunta. Prueba, por ejemplo: «top 5 en Japón» o «¿cuántos shooters hay?».",
            EnrutadorReglas.Ruta));
    }

    /// <summary>Herramientas disponibles en el servidor MCP.</summary>
    [HttpGet("herramientas")]
    public async Task<IActionResult> Herramientas(CancellationToken ct)
    {
        var herramientas = await cliente.ListarHerramientasAsync(ct);
        return Ok(herramientas.Select(h => new { h.Name, h.Description }));
    }
}
