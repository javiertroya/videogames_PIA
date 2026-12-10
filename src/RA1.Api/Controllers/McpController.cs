using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RA1.Api.Mcp;

namespace RA1.Api.Controllers;

/// <summary>Consultas en lenguaje natural mediante el servidor MCP.</summary>
[ApiController]
[Authorize]
[Route("api/mcp")]
public class McpController(ClienteMcp cliente) : ControllerBase
{
    /// <summary>Herramientas disponibles en el servidor MCP.</summary>
    [HttpGet("herramientas")]
    public async Task<IActionResult> Herramientas(CancellationToken ct)
    {
        var herramientas = await cliente.ListarHerramientasAsync(ct);
        return Ok(herramientas.Select(h => new { h.Name, h.Description }));
    }
}
