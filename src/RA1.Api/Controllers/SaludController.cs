using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using RA1.Contracts;
using RA1.Infrastructure.Opciones;

namespace RA1.Api.Controllers;

/// <summary>
/// Endpoint de comprobación de la fase 0: confirma que la API arranca y que lee
/// appsettings.json mediante el patrón Options.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SaludController(
    IOptions<PersistenciaOptions> persistencia,
    IOptions<McpOptions> mcp) : ControllerBase
{
    [HttpGet]
    public ActionResult<ConfiguracionDto> Get() =>
        Ok(new ConfiguracionDto(persistencia.Value.Modo, mcp.Value.Enrutador));
}
