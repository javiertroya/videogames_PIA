using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RA1.Api.Seguridad;
using RA1.Contracts;
using RA1.Infrastructure.Importacion;

namespace RA1.Api.Controllers;

/// <summary>Importación del dataset de Kaggle. Solo para administradores.</summary>
[ApiController]
[Authorize(Policy = AutenticacionExtensions.PoliticaAdmin)]
[Route("api/importacion")]
public class ImportacionController(ServicioImportacion importacion) : ControllerBase
{
    /// <summary>Importa el CSV de Kaggle a la memoria (DataSet) o a MySQL.</summary>
    [HttpPost]
    [ProducesResponseType<ImportacionResultado>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ImportacionResultado>> Importar(
        [FromQuery, Required] DestinoImportacion? destino, CancellationToken ct) =>
        Ok(await importacion.ImportarAsync(destino!.Value, ct));

    /// <summary>Copia a MySQL todos los juegos que hay en memoria.</summary>
    [HttpPost("migrar")]
    [ProducesResponseType<ImportacionResultado>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ImportacionResultado>> Migrar(CancellationToken ct) =>
        Ok(await importacion.MigrarMemoriaAMySqlAsync(ct));
}
