using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using RA1.Contracts;
using RA1.Infrastructure.Opciones;

namespace RA1.Api.Controllers;

/// <summary>Configuración activa, para mostrarla en las pantallas de los clientes.</summary>
[ApiController]
[Authorize]
[Route("api/configuracion")]
public class ConfiguracionController(
    IOptions<PersistenciaOptions> persistencia,
    IOptions<McpOptions> mcp) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<ConfiguracionDto>(StatusCodes.Status200OK)]
    public ActionResult<ConfiguracionDto> Obtener() =>
        Ok(new ConfiguracionDto(persistencia.Value.Modo, mcp.Value.Enrutador));
}
